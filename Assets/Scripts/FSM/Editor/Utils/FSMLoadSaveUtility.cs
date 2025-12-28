using System;
using System.Collections.Generic;
using System.Linq;
using FSM.Editor.Nodes;
using FSM.Runtime.Data;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace FSM.Editor.Utils
{
    public class FSMLoadSaveUtility
    {
        private readonly FSMGraphView _graphView;
        private readonly FSMDataObject _data;
        private readonly HashSet<FSMStateNode> _dataNodes;
        private FSMEntryPointNode _entryNode;
        private int _idNumber;
        
        public FSMLoadSaveUtility(FSMGraphView graph, FSMDataObject dataObject) 
        {
            _graphView = graph;
            _data = dataObject;
            _dataNodes = new();
            Load();
        }
        
        void Load()
        {
            var entryNode = new FSMEntryPointNode();
            _graphView.Reset();
            _graphView.AddNode(entryNode, Vector2.zero);
            
            var tempNodes = new Dictionary<int, (NodeData, FSMStateNode)>();

            foreach (var linkedNode in _data.Nodes)
            { 
                var graphNode = AddNode(linkedNode.Data, linkedNode.NodeData.Position);
                graphNode.SetId(linkedNode.NodeData.Id);
                _dataNodes.Add(graphNode);
                tempNodes.Add(linkedNode.NodeData.Id, (linkedNode.NodeData, graphNode));
                if (linkedNode.IsEntry)
                    _graphView.AddEdge(entryNode.OutputPort, graphNode.InputPort);
            }

            foreach (var (nodeData, graphNode) in tempNodes.Values)
            {
                foreach (var nodeId in nodeData.Connections)
                {
                    var connectedTo = tempNodes[nodeId].Item2;
                    _graphView.AddEdge(graphNode.OutputPort, connectedTo.InputPort);
                }

                graphNode.RefreshPorts();
            }
        }
        
        public void Save()
        {
            var finalNodes = new List<FSMLinkedStateData>();

            RecalculateIds();
            
            foreach (var node in _dataNodes)
            {
                var connections = new List<int>();
                foreach (var edge in node.OutputPort.connections)
                {
                    var connectedTo = edge.input.node;
                    if (connectedTo is not FSMStateNode connectedNode) continue;
                    connections.Add(connectedNode.Id);
                }
                
                var nodeData = new NodeData(node.Id, node.GetPosition().position, connections);
                var linkedToNodeData = new FSMLinkedStateData(node.Data, nodeData, node.ConnectedToEntryNode);
                finalNodes.Add(linkedToNodeData);
            }
            
            _data.Nodes = finalNodes;
            EditorUtility.SetDirty(_data);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
        
        FSMStateNode AddNode(FSMStateData data, Vector2 position)
        {
            var dataNode = new FSMStateNode(data);
            _graphView.AddNode(dataNode, position);
            _dataNodes.Add(dataNode);
            return dataNode;
        }

        public void TryCreateAt(object o, Vector2 graphMousePosition)
        {
            switch (o)
            {
                case Type t:
                {
                    var so = (FSMStateData)ScriptableObject.CreateInstance(t);
                    so.name = t.Name;
                    AssetDatabase.AddObjectToAsset(so, AssetDatabase.GetAssetPath(_data));
                    AssetDatabase.SaveAssets();
                    var node = AddNode(so, graphMousePosition);
                    node.SetId(_idNumber++);
                    break;
                }
                
                case FSMStateData d:
                {
                    var node = AddNode(d, graphMousePosition);
                    node.SetId(_idNumber++);
                    break;
                }
                
                default:
                    throw new ArgumentOutOfRangeException($"{o.GetType()} is not supported");
            }
        }

        public void RemoveNodes(List<GraphElement> stateElementsToRemove)
        {
            if (stateElementsToRemove == null || stateElementsToRemove.Count == 0) return;
            
            var pathToDataObject = AssetDatabase.GetAssetPath(_data);

            foreach (var node in stateElementsToRemove)
            {
                if (node is not FSMStateNode stateNode) continue;
                
                _dataNodes.Remove(stateNode);
                var pathToData = AssetDatabase.GetAssetPath(stateNode.Data);
                if (!pathToData.Contains(pathToDataObject))
                {
                    // this asset is not added to this data object
                    continue;
                }
                Undo.DestroyObjectImmediate(stateNode.Data);
            }
        }
        
        void RecalculateIds()
        {
            _idNumber = 1;
            
            foreach (var node in _dataNodes.OrderBy(n=> n.Id))
                node.SetId(_idNumber++);
        }
    }
}
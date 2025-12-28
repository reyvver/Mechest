using System.Collections.Generic;
using FSM.Editor.Nodes;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace FSM.Editor
{
    public class FSMGraphView : GraphView
    {
        private MiniMap _miniMap;
        private StyleSheet _nodeStyleSheet;

        public FSMGraphView()
        {
            SetUpVisuals();
            AddManipulators();
            AddMiniMap();
        }

        void SetUpVisuals()
        {
            var grid = new GridBackground();
            Insert(0, grid);
            grid.StretchToParentSize();

            _nodeStyleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/Scripts/FSM/Editor/Resources/FSMNodeStyle.uss");
            var stylesheet = AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/Scripts/FSM/Editor/Resources/FSMGraphStyle.uss");
            styleSheets.Add(stylesheet);
        }

        void AddManipulators()
        {
            SetupZoom(ContentZoomer.DefaultMinScale, ContentZoomer.DefaultMaxScale);
            this.AddManipulator(new ContentDragger());
            this.AddManipulator(new SelectionDragger());
            this.AddManipulator(new RectangleSelector());
        }

        void AddMiniMap()
        {
            _miniMap = new MiniMap { anchored = true };
            this.Add(_miniMap);
            this.RegisterCallback<GeometryChangedEvent>(_ => UpdateMiniMapPosition());
            UpdateMiniMapPosition();
        }

        void UpdateMiniMapPosition()
        {
            const float width = 200;
            const float height = 140;
            const float padding = 10;
            
            var x = contentRect.width - width - padding;
            var y = padding;

            _miniMap.SetPosition(new Rect(x, y, width, height));
        }

        internal void AddEdge(Port inputPort, Port outputPort)
        {
            var edge = inputPort.ConnectTo(outputPort);
            edge.UpdateEdgeControl();
            edge.UpdatePresenterPosition();
            AddElement(edge);
        }
        
        internal void AddNode(FSMNodeBase node, Vector2 position = default)
        {
            node.Draw();
            node.SetPosition(position);
            node.extensionContainer.styleSheets.Add(_nodeStyleSheet);
            AddElement(node);
        }

        public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
        {
            var compatiblePorts = new List<Port>();

            ports.ForEach(p =>
            {
                if (p == startPort || p.node == startPort.node || p.direction == startPort.direction) return;
                compatiblePorts.Add(p);
            });

            return compatiblePorts;
        }

        internal void Reset()
        {
            foreach (var edge in edges)
            {
                RemoveElement(edge);
            }

            foreach (var node in nodes)
            {
                RemoveElement(node);
            }
        }
    }
}
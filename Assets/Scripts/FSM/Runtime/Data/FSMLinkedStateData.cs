using System;
using System.Collections.Generic;
using UnityEngine;

namespace FSM.Runtime.Data
{
    [Serializable]
    public class FSMLinkedStateData
    {
        [field: SerializeField] public FSMStateData Data { get; private set; }
        [field: SerializeField] public NodeData NodeData { get; private set; }
        [field: SerializeField] public bool IsEntry  { get; private set; }
        
        public FSMLinkedStateData(FSMStateData data, NodeData nodeData, bool isEntry)
        {
            Data = data;
            NodeData = nodeData;
            IsEntry = isEntry;
        }
    }
    
    [Serializable]
    public struct NodeData
    {
        [field: SerializeField] public int Id { get; private set; }
        [field: SerializeField] public Vector2 Position { get; private set; }
        [field: SerializeField] public List<int> Connections { get; private set; }

        public NodeData(int id, Vector2 position, List<int> connections)
        {
            Id = id;
            Position = position;
            Connections = connections;
        }
    }
}
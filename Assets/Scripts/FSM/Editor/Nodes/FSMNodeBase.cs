using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace FSM.Editor.Nodes
{
    public abstract class FSMNodeBase : Node
    {
        public Port OutputPort { get; }
        public int Id { get;  private set; }

        protected FSMNodeBase(Port.Capacity outputPortCapacity)
        {
            OutputPort = CreatePort("Output", Direction.Output, outputPortCapacity);
            outputContainer.Add(OutputPort);
        }
            
        internal abstract void Draw();

        internal void SetPosition(Vector2 position)
        {
            if (position.Equals(default)) return;
            SetPosition(new Rect(position, contentRect.size));
        }

        internal virtual void SetId(int id)
        {
            Id = id;
        }
        
        protected Port CreatePort(string portName, Direction direction, Port.Capacity capacity)
        {
            var port = InstantiatePort(Orientation.Horizontal, direction, capacity, typeof(bool));
            port.portName = portName;
            return port;
        }
    }
}
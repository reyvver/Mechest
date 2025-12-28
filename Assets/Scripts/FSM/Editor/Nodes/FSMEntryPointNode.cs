using System;
using UnityEditor.Experimental.GraphView;

namespace FSM.Editor.Nodes
{
    [Serializable]
    public class FSMEntryPointNode : FSMNodeBase
    {
        public FSMEntryPointNode() : base(Port.Capacity.Single) { }

        internal override void Draw()
        {
            title = "Entry Point";
            
            capabilities &= ~Capabilities.Movable;
            capabilities &= ~Capabilities.Deletable;
            capabilities &= ~Capabilities.Collapsible;

            RefreshExpandedState();
            RefreshPorts();
            SetId(0);
        }
    }
}
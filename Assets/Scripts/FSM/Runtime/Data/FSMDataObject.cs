using System.Collections.Generic;
using UnityEngine;

namespace FSM.Runtime.Data
{
    [CreateAssetMenu(fileName = "FSMBehaviour", menuName = "FSM/FSMBehaviour")]
    public class FSMDataObject : ScriptableObject
    {
        public List<FSMLinkedStateData> Nodes = new();
    }
}
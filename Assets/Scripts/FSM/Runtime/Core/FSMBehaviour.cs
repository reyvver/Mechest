using System;
using System.Collections.Generic;
using FSM.Runtime.Data;

namespace FSM.Runtime.Core
{
    public class FSMBehaviour
    {
        private readonly Dictionary<FSMStateBase, List<FSMStateBase>> _statesTree;
        private FSMStateBase _currentState;
        private bool _stateChangedThisFrame;

        private FSMBehaviour(FSMStateBase entryPointState, 
            Dictionary<FSMStateBase, List<FSMStateBase>> allStatesTree)
        {
            _currentState = entryPointState;
            _currentState.OnEnter(null);
            _statesTree = allStatesTree;
        }

        public void Update()
        {
            _currentState.OnUpdate();
            _stateChangedThisFrame = false;
            if (!_currentState.CanExit()) return;
            TryEnterNextState();
        }

        public void FixedUpdate()
        {
            if (_stateChangedThisFrame) return;
            _currentState.OnFixedUpdate();
        }

        public void LateUpdate()
        {
            if (_stateChangedThisFrame) return;
            _currentState.OnLaterUpdate();
        }

        void TryEnterNextState()
        {
            foreach (var nextState in _statesTree[_currentState])
            {
                if (nextState.CanEnter())
                {
                    _currentState.OnExit(nextState);
                    nextState.OnEnter(_currentState);
                    _currentState = nextState;
                    _stateChangedThisFrame = true;
                    break;
                }
            }
        }

        public void Stop()
        {
            _currentState?.OnExit(null);
            _currentState = null;

            foreach (var state in _statesTree.Keys)
                state.Dispose();
            
            _statesTree.Clear();
        }

        ~FSMBehaviour()
        {
            Stop();
        }

        [ThreadStatic] private static Dictionary<int, FSMStateBase> _cache;
        
        public static FSMBehaviour Create(FSMDataObject dataObject, IFSMStatesResolver statesResolver)
        {
            _cache ??= new Dictionary<int, FSMStateBase>();
            _cache.Clear();
            
            FSMStateBase entryPointState = null;
            Dictionary<FSMStateBase, List<FSMStateBase>> allStatesTree = new();

            foreach (var linkedStateData in dataObject.Nodes)
            {
                var fsmState = statesResolver.ResolveState(linkedStateData.Data);
                allStatesTree.Add(fsmState, new List<FSMStateBase>());
                _cache.Add(linkedStateData.NodeData.Id, fsmState);
                if (linkedStateData.IsEntry)
                    entryPointState = fsmState;
            }

            foreach (var linkedStateData in dataObject.Nodes)
            {
                var state = _cache[linkedStateData.NodeData.Id];
                
                foreach (var nodeId in linkedStateData.NodeData.Connections)
                    allStatesTree[state].Add(_cache[nodeId]);
            }
            
            return new FSMBehaviour(entryPointState, allStatesTree);
        }
    }
}
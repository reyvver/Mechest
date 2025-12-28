using FSM.Runtime.Core;

namespace FSM.Runtime.Data
{ 
    public abstract class FSMState<TData> : FSMStateBase where TData : FSMStateData
    {
        protected readonly TData Data;
        private bool _entered;
        
        protected FSMState(TData data)
        {
            Data = data;
        }

        public override void OnEnter(FSMStateBase previous)
        {
            base.OnEnter(previous);
            _entered = true;
        }

        public override void OnExit(FSMStateBase next)
        {
            base.OnExit(next);
            _entered = false;
        }

        public override bool CanEnter()
        {
            return !_entered;
        }

        public override bool CanExit()
        {
            return _entered;
        }
    }
}
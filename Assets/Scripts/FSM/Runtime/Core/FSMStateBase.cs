using System;

namespace FSM.Runtime.Core
{
    public abstract class FSMStateBase : IDisposable
    {
        public virtual void OnUpdate() {}
        public virtual void OnFixedUpdate() {}
        public virtual void OnLaterUpdate() {}
        public virtual void OnEnter(FSMStateBase previous) {}
        public virtual void OnExit(FSMStateBase next) {}
        public virtual bool CanEnter() => true;
        public virtual bool CanExit() => true;
        public virtual void Dispose() { }
    }
}
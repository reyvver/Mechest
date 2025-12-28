using FSM.Runtime.Data;

namespace FSM.Runtime.Core
{
    public interface IFSMStatesResolver
    {
        FSMStateBase ResolveState(FSMStateData data);
    }
}
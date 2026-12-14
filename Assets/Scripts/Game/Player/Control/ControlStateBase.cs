using Reverie.Framework;

namespace Reverie.Game
{
    /// <summary>控制层状态基类，提供状态机与玩家上下文引用。</summary>
    public abstract class ControlStateBase : FsmState<ControlStateId>
    {
        protected readonly ControlStateMachine Machine;
        protected readonly PlayerContext Ctx;

        protected ControlStateBase(ControlStateMachine machine)
        {
            Machine = machine;
            Ctx = machine.Ctx;
        }
    }
}

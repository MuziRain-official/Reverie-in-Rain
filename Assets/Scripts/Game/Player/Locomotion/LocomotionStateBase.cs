using Reverie.Framework;

namespace Reverie.Game
{
    /// <summary>运动层状态基类，提供状态机、玩家上下文与输入引用。</summary>
    public abstract class LocomotionStateBase : FsmState<LocomotionStateId>
    {
        protected readonly LocomotionStateMachine Machine;
        protected readonly PlayerContext Ctx;
        protected readonly PlayerInput Input;

        protected LocomotionStateBase(LocomotionStateMachine machine)
        {
            Machine = machine;
            Ctx = machine.Ctx;
            Input = Ctx.Input;
        }
    }
}

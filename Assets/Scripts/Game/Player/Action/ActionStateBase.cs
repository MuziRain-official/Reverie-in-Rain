using Reverie.Framework;

namespace Reverie.Game
{
    /// <summary>行为层状态基类，提供状态机、玩家上下文与输入引用。</summary>
    public abstract class ActionStateBase : FsmState<ActionStateId>
    {
        protected readonly ActionStateMachine Machine;
        protected readonly PlayerContext Ctx;
        protected readonly PlayerInput Input;

        protected ActionStateBase(ActionStateMachine machine)
        {
            Machine = machine;
            Ctx = machine.Ctx;
            Input = Ctx.Input;
        }
    }
}

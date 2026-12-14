using Reverie.Framework;

namespace Reverie.Game
{
    /// <summary>
    /// 行为层状态机：管理攻击、冲刺、滑铲等独立行为，与运动层正交运行。
    /// None 表示没有占用行为层，由它读取输入决定是否启动新动作。
    /// </summary>
    public class ActionStateMachine : FsmBase<ActionStateId>
    {
        public PlayerContext Ctx { get; }

        public bool IsNone => Is(ActionStateId.None);
        public bool IsBusy => !Is(ActionStateId.None);

        public ActionStateMachine(PlayerContext ctx)
        {
            Ctx = ctx;
            Register(ActionStateId.None, new ActionNoneState(this));
            Register(ActionStateId.Combat, new CombatState(this));
            Register(ActionStateId.Dash, new DashState(this));
            Register(ActionStateId.Slide, new SlideState(this));
        }

        /// <summary>强制结束当前行为，回到 None。</summary>
        public void ForceStop()
        {
            if (IsRunning && !Is(ActionStateId.None))
                ChangeState(ActionStateId.None);
        }

        /// <summary>重新进入指定行为；目标正是当前状态时先回 None 再进入，以重播进入逻辑。</summary>
        public void Restart(ActionStateId id)
        {
            if (!IsRunning) return;

            if (Is(id))
                ChangeState(ActionStateId.None);
            ChangeState(id);
        }
    }
}

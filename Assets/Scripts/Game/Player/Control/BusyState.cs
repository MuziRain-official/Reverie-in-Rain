namespace Reverie.Game
{
    /// <summary>
    /// 受控状态：玩家处于坐火休息、开宝箱、过场动画等由外部流程控制的场合。
    /// 进入时屏蔽输入并强制结束行为层动作，直到外部结束受控状态后恢复。
    /// </summary>
    public class BusyState : ControlStateBase
    {
        public BusyState(ControlStateMachine machine) : base(machine) { }

        public override void OnEnter()
        {
            Ctx.Action.ForceStop();
        }
    }
}

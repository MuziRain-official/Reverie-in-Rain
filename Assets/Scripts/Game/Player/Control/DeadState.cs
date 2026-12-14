namespace Reverie.Game
{
    /// <summary>死亡状态：永久屏蔽输入并终止行为动作，运动层继续处理物理下落与碰撞。</summary>
    public class DeadState : ControlStateBase
    {
        public DeadState(ControlStateMachine machine) : base(machine) { }

        public override void OnEnter()
        {
            Ctx.Action.ForceStop();
            Ctx.Motor.ClearExternalVelocity();
        }
    }
}

using UnityEngine;

namespace Reverie.Game
{
    /// <summary>眩晕状态：屏蔽输入、强制结束行为动作，持续时间结束后恢复为正常状态。</summary>
    public class StunnedState : ControlStateBase
    {
        private float _timer;

        public StunnedState(ControlStateMachine machine) : base(machine) { }

        public override void OnEnter()
        {
            _timer = Machine.ConsumeStunDuration();
            Ctx.Action.ForceStop();
        }

        public override void OnUpdate()
        {
            _timer -= Time.deltaTime;
            if (_timer <= 0f)
                Machine.ChangeState(ControlStateId.Normal);
        }
    }
}

using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 冲刺行为：固定方向与速度的爆发位移，包含尾部后摇与取消窗口。
    /// 任意阶段可被攻击取消进入冲刺攻击；后摇窗口可再次冲刺或衔接疾跑。
    /// </summary>
    public class DashState : ActionStateBase
    {
        private float _time;
        private int _direction;

        public DashState(ActionStateMachine machine) : base(machine) { }

        public override void OnEnter()
        {
            _time = 0f;
            _direction = Ctx.Facing;

            Ctx.SetFacing(_direction);
            Ctx.Motor.SetVertical(0f);
            Ctx.Motor.SetHorizontal(_direction * Ctx.Config.Dash.Speed);
            Ctx.Animation.SetAction(PlayerAnim.Dash, 1f, true);
        }

        public override void OnUpdate()
        {
            if (!Ctx.Grounded)
            {
                Machine.ChangeState(ActionStateId.None);
                return;
            }

            _time += Time.deltaTime;
            var config = Ctx.Config.Dash;

            if (Input.AttackPressed)
            {
                Ctx.PendingAttackEntry = AttackEntry.Sprint;
                Machine.ChangeState(ActionStateId.Combat);
                return;
            }

            if (_time >= config.CancelTime)
            {
                if (Input.SprintPressed)
                {
                    Machine.Restart(ActionStateId.Dash);
                    return;
                }

                if (Input.SprintHeld && Mathf.Abs(Input.MoveAxis.x) > 0.01f)
                {
                    Machine.ChangeState(ActionStateId.None);
                    return;
                }

                float span = Mathf.Max(config.Duration - config.CancelTime, 0.001f);
                float t = Mathf.Clamp01((_time - config.CancelTime) / span);
                Ctx.Motor.SetHorizontal(_direction * Mathf.Lerp(config.Speed, 0f, t));
            }
            else
            {
                Ctx.Motor.SetHorizontal(_direction * config.Speed);
            }

            if (_time >= config.Duration)
                Machine.ChangeState(ActionStateId.None);
        }

        public override void OnExit()
        {
            Ctx.Animation.ClearAction();
        }
    }
}

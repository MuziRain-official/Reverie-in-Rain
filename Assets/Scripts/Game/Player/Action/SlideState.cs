using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 滑铲行为：贴地高速滑行并从后摇窗口线性减速。
    /// 后摇窗口内可被攻击、冲刺取消，或再次按下蹲键结束滑铲。
    /// </summary>
    public class SlideState : ActionStateBase
    {
        private float _time;
        private int _direction;

        public SlideState(ActionStateMachine machine) : base(machine) { }

        public override void OnEnter()
        {
            _time = 0f;

            float axis = Input.MoveAxis.x;
            _direction = Mathf.Abs(axis) > 0.01f ? (int)Mathf.Sign(axis) : Ctx.Facing;

            Ctx.SetFacing(_direction);
            Ctx.Motor.SetVertical(0f);
            Ctx.Motor.SetHorizontal(_direction * Ctx.Config.Slide.Speed);
            Ctx.Animation.SetAction(PlayerAnim.Slide, 1f, true);
        }

        public override void OnUpdate()
        {
            if (!Ctx.Grounded)
            {
                Machine.ChangeState(ActionStateId.None);
                return;
            }

            _time += Time.deltaTime;
            var config = Ctx.Config.Slide;

            if (_time >= config.CancelTime)
            {
                if (Input.AttackPressed)
                {
                    Ctx.PendingAttackEntry = AttackEntry.Ground;
                    Machine.ChangeState(ActionStateId.Combat);
                    return;
                }

                if (Input.SprintPressed)
                {
                    Machine.ChangeState(ActionStateId.Dash);
                    return;
                }

                if (Input.CrouchPressed)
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

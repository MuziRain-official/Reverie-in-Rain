using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 滑铲：一段贴地滑行 + 片段尾部起身后摇。
    /// 乔安娜_滑铲是一次性片段（10 帧），没有独立结束动画，起身就做在片段尾部。
    /// 触发：移动/疾跑中按 Ctrl（边沿）；或下蹲中推摇杆（上升沿）。
    ///
    /// 后摇窗口内可取消：
    ///   攻击      → Attack
    ///   Shift 按下 → Dash
    ///   Ctrl 再按  → Ground（自动落回下蹲）
    /// 后摇阶段速度线性衰减到 0。
    /// </summary>
    public class SlideState : GroundedState
    {
        private float _time;
        private int   _dir;

        public SlideState(PlayerStateMachine machine) : base(machine) { }

        public override void OnEnter()
        {
            base.OnEnter();
            _time = 0f;

            float axis = Input.MoveAxis.x;
            _dir = Mathf.Abs(axis) > 0.01f ? (int)Mathf.Sign(axis) : Ctx.Facing;
            SetFacing(_dir);

            Anim.Play(PlayerAnim.Slide, 0, 0f);
            Move(_dir * Ctx.Move.SlideSpeed);
        }

        public override void OnUpdate()
        {
            if (CheckFell()) return;
            _time += Time.deltaTime;
            var cfg = Ctx.Move;

            if (_time >= cfg.SlideCancelTime)
            {
                // —— 后摇窗口：开放取消输入 ——
                if (Input.AttackPressed)
                {
                    Ctx.AttackEntry = AttackEntry.Ground;
                    Machine.ChangeState(PlayerStateId.Attack);
                    return;
                }
                if (Input.SprintPressed)
                {
                    Machine.ChangeState(PlayerStateId.Dash);
                    return;
                }
                if (Input.CrouchPressed)
                {
                    Machine.ChangeState(PlayerStateId.Ground); // 回下蹲
                    return;
                }

                // 速度线性衰减到停
                float span = Mathf.Max(cfg.SlideDuration - cfg.SlideCancelTime, 0.001f);
                float k    = Mathf.Clamp01((_time - cfg.SlideCancelTime) / span);
                Move(_dir * Mathf.Lerp(cfg.SlideSpeed, 0f, k));
            }
            else
            {
                Move(_dir * cfg.SlideSpeed);
            }

            if (_time >= cfg.SlideDuration)
                Machine.ChangeState(PlayerStateId.Ground);
        }
    }
}

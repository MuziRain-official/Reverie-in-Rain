using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 冲刺：一段爆发位移 + 片段尾部后摇。
    /// 乔安娜_冲刺是一次性片段（6 帧 = 0.5s），后摇就做在片段尾部，没有独立停止动画，
    /// 所以用两个参数描述：Duration = 总时长，CancelTime = 后摇窗口开启时刻。
    ///
    /// 攻击（任意阶段）→ Attack（AttackEntry.Sprint 冲刺攻击）
    /// 后摇窗口内还可取消：
    ///   Shift 再按下     → Dash（连冲）
    ///   Shift 按住 + 位移 → Ground（自动续疾跑）
    /// 后摇阶段速度线性衰减到 0。
    /// </summary>
    public class DashState : GroundedState
    {
        private float _time;
        private int   _dir;

        public DashState(PlayerStateMachine machine) : base(machine) { }

        public override void OnEnter()
        {
            base.OnEnter();
            _time = 0f;
            _dir  = Ctx.Facing;
            SetFacing(_dir);
            Anim.Play(PlayerAnim.Dash, 0, 0f);
            Move(_dir * Ctx.Move.DashSpeed);
        }

        public override void OnUpdate()
        {
            if (CheckFell()) return;
            _time += Time.deltaTime;
            var cfg = Ctx.Move;

            // 冲刺攻击：任意阶段按攻击都打断冲刺，进冲刺攻击
            if (Input.AttackPressed)
            {
                Ctx.AttackEntry = AttackEntry.Sprint;
                Machine.ChangeState(PlayerStateId.Attack);
                return;
            }

            if (_time >= cfg.DashCancelTime)
            {
                // —— 后摇窗口：开放取消输入 ——
                if (Input.SprintPressed)
                {
                    Machine.ChangeState(PlayerStateId.Dash); // 连冲
                    return;
                }
                if (Input.SprintHeld && Mathf.Abs(Input.MoveAxis.x) > 0.01f)
                {
                    Machine.ChangeState(PlayerStateId.Ground); // 续疾跑（Ground.OnEnter 自动落疾跑子模式）
                    return;
                }

                // 速度线性衰减到停
                float span = Mathf.Max(cfg.DashDuration - cfg.DashCancelTime, 0.001f);
                float k    = Mathf.Clamp01((_time - cfg.DashCancelTime) / span);
                Move(_dir * Mathf.Lerp(cfg.DashSpeed, 0f, k));
            }
            else
            {
                Move(_dir * cfg.DashSpeed);
            }

            if (_time >= cfg.DashDuration)
                Machine.ChangeState(PlayerStateId.Ground);
        }
    }
}

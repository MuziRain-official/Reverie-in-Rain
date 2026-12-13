using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 下蹲：三段式动画——下蹲压入（一次性）→ 保持蹲姿（循环，按住 Ctrl 期间）→ 起身（一次性，播完回地面）。
    /// 松开 Ctrl 触发起身；起身期间输入锁定（0.4s 很短）。
    ///
    /// 保持期间派生：
    ///   推摇杆（上升沿）→ Slide（蹲着起步滑铲；上升沿防按住摇杆滑完自动再滑）
    ///   攻击            → Attack（AttackEntry.Crouch → 下蹲攻击）
    /// </summary>
    public class CrouchState : GroundedState
    {
        private enum Phase { Enter, Hold, Exit }

        private const float EnterTime = 0.333f; // 乔安娜_下蹲（压入）
        private const float ExitTime  = 0.417f; // 乔安娜_起身

        /// <summary>
        /// 下蹲攻击结束时仍按住 Ctrl，由 AttackState 置位，让本状态直接进入「保持蹲姿」阶段，
        /// 不重播压入动画、也不经过地面的站姿帧。
        /// </summary>
        public static bool ResumeHold;

        private Phase _phase;
        private float _timer;
        private bool  _moving;

        public CrouchState(PlayerStateMachine machine) : base(machine) { }

        public override void OnEnter()
        {
            base.OnEnter();

            if (ResumeHold)
            {
                ResumeHold = false;
                _phase     = Phase.Hold;
                _moving    = Mathf.Abs(Input.MoveAxis.x) > 0.01f;
                Anim.Play(PlayerAnim.CrouchHold, 0, 0f);
                Move(0f);
                return;
            }

            _phase  = Phase.Enter;
            _timer  = EnterTime;
            _moving = Mathf.Abs(Input.MoveAxis.x) > 0.01f;
            Anim.Play(PlayerAnim.Crouch, 0, 0f);
            Move(0f);
        }

        public override void OnUpdate()
        {
            if (CheckFell()) return;

            switch (_phase)
            {
                case Phase.Enter:
                    // 压入播完 → 保持蹲姿循环
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f)
                    {
                        _phase = Phase.Hold;
                        Anim.Play(PlayerAnim.CrouchHold, 0, 0f);
                    }
                    return;

                case Phase.Hold:
                    // 松开 Ctrl → 起身（播完回地面）
                    if (!Input.CrouchHeld)
                    {
                        _phase = Phase.Exit;
                        _timer = ExitTime;
                        Anim.Play(PlayerAnim.CrouchUp, 0, 0f);
                        return;
                    }

                    // 滑铲：推摇杆的上升沿触发
                    bool moving = Mathf.Abs(Input.MoveAxis.x) > 0.01f;
                    if (moving && !_moving)
                    {
                        Machine.ChangeState(PlayerStateId.Slide);
                        return;
                    }
                    _moving = moving;

                    // 下蹲攻击
                    if (Input.AttackPressed)
                    {
                        Ctx.AttackEntry = AttackEntry.Crouch;
                        Machine.ChangeState(PlayerStateId.Attack);
                    }
                    return;

                case Phase.Exit:
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f)
                        Machine.ChangeState(PlayerStateId.Ground);
                    return;
            }
        }
    }
}

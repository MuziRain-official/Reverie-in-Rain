using Reverie.Framework;
using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 控制层状态机：管理正常、受击、眩晕、死亡四种权限状态。
    /// 非正常状态屏蔽玩家输入并强制终止行为层动作，运动层继续处理重力与落地。
    /// </summary>
    public class ControlStateMachine : FsmBase<ControlStateId>
    {
        public PlayerContext Ctx { get; }

        private float _invincibleTimer;

        public bool InputEnabled => Is(ControlStateId.Normal);
        public bool IsInvincible => _invincibleTimer > 0f;

        public ControlStateMachine(PlayerContext ctx)
        {
            Ctx = ctx;
            Register(ControlStateId.Normal, new NormalState(this));
            Register(ControlStateId.Hurt, new HurtState(this));
            Register(ControlStateId.Stunned, new StunnedState(this));
            Register(ControlStateId.Dead, new DeadState(this));
        }

        /// <summary>推进无敌计时。</summary>
        public void TickInvincibility(float dt)
        {
            if (_invincibleTimer > 0f)
                _invincibleTimer = Mathf.Max(0f, _invincibleTimer - dt);
        }

        /// <summary>授予一段无敌时间，已有无敌时间更长时保持不变。</summary>
        public void GrantInvincibility(float seconds)
        {
            _invincibleTimer = Mathf.Max(_invincibleTimer, seconds);
        }

        /// <summary>结算仲裁后的控制请求。</summary>
        public void ApplyRequest(PlayerRequest request)
        {
            if (Is(ControlStateId.Dead)) return;

            switch (request.Type)
            {
                case PlayerRequestType.Death:
                    ChangeState(ControlStateId.Dead);
                    break;

                case PlayerRequestType.Hurt:
                    if (IsInvincible) return;
                    PendingKnockback = request.Velocity;
                    ChangeState(ControlStateId.Hurt);
                    break;

                case PlayerRequestType.Stun:
                    if (IsInvincible) return;
                    PendingStunDuration = request.Duration > 0f
                        ? request.Duration
                        : Ctx.Config.Control.StunTime;
                    ChangeState(ControlStateId.Stunned);
                    break;
            }
        }

        internal Vector2 PendingKnockback { get; private set; }
        internal float PendingStunDuration { get; private set; }

        internal Vector2 ConsumeKnockback()
        {
            var velocity = PendingKnockback;
            PendingKnockback = Vector2.zero;
            return velocity;
        }

        internal float ConsumeStunDuration()
        {
            var duration = PendingStunDuration;
            PendingStunDuration = 0f;
            return duration;
        }
    }
}

using UnityEngine;

namespace Reverie.Game
{
    /// <summary>受击状态：屏蔽输入、强制结束行为动作，在硬直时间内逐渐衰减击退外力。</summary>
    public class HurtState : ControlStateBase
    {
        private float _duration;
        private float _timer;
        private Vector2 _knockback;

        public HurtState(ControlStateMachine machine) : base(machine) { }

        public override void OnEnter()
        {
            _duration = Ctx.Config.Control.HurtStunTime;
            _timer = _duration;
            _knockback = Machine.ConsumeKnockback();

            Machine.GrantInvincibility(Ctx.Config.Control.InvincibilityTime);
            Ctx.Action.ForceStop();
            Ctx.Motor.SetExternalVelocity(_knockback);
        }

        public override void OnUpdate()
        {
            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                Ctx.Motor.ClearExternalVelocity();
                Machine.ChangeState(ControlStateId.Normal);
                return;
            }

            float ratio = _duration > 0f ? Mathf.Clamp01(_timer / _duration) : 0f;
            Ctx.Motor.SetExternalVelocity(_knockback * ratio);
        }

        public override void OnExit()
        {
            Ctx.Motor.ClearExternalVelocity();
        }
    }
}

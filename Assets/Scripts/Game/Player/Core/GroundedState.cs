using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 贴地状态的公共基类：进状态时把 y 速度清零，提供 Move / CheckFell。
    /// Ground / Dash / Slide / Crouch / Land 都继承它。
    /// </summary>
    public abstract class GroundedState : PlayerStateBase
    {
        protected GroundedState(PlayerStateMachine machine) : base(machine) { }

        public override void OnEnter()
        {
            var v = Rb.linearVelocity;
            v.y = 0f;                 // 贴地
            Rb.linearVelocity = v;
        }

        /// <summary>设水平速度（保留当前 y）。</summary>
        protected void Move(float speed)
        {
            var v = Rb.linearVelocity;
            v.x = speed;
            Rb.linearVelocity = v;
        }

        // CheckFell 上移到 PlayerStateBase（改用 Ctx.Grounded 碰撞接触判断）
    }
}

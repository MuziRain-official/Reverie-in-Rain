using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 玩家黑板：集中保存组件引用、服务对象、三域状态机与跨域共享状态。
    /// 各状态只通过本对象访问玩家能力，不直接依赖 PlayerController。
    /// </summary>
    public class PlayerContext
    {
        // 组件与服务
        public Transform Transform;
        public Rigidbody2D Rb;
        public Animator Anim;
        public PlayerConfig Config;
        public PlayerInput Input;
        public InputBuffer InputBuffer;
        public PlayerMotor Motor;
        public PlayerAnimationDriver Animation;
        public PlayerRequestArbiter Arbiter;
        public AttackRunner AttackRunner;

        // 三个状态域
        public ControlStateMachine Control;
        public LocomotionStateMachine Locomotion;
        public ActionStateMachine Action;

        // 跨域共享状态
        public int Facing = 1;
        public bool Grounded;

        // 行为层入口请求：触发方在进入战斗行为前写入，战斗状态进入时消费并复位。
        public AttackEntry PendingAttackEntry = AttackEntry.Ground;

        /// <summary>设置水平朝向并翻转动画挂点缩放。</summary>
        public void SetFacing(float direction)
        {
            if (Mathf.Abs(direction) < 0.01f) return;

            Facing = direction > 0f ? 1 : -1;

            var scale = Anim.transform.localScale;
            scale.x = Mathf.Abs(scale.x) * Facing;
            Anim.transform.localScale = scale;
        }
    }
}

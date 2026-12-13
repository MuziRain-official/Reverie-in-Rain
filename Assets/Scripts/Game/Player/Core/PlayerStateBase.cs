using Reverie.Framework;
using UnityEngine;

namespace Reverie.Game
{
    public class PlayerStateBase : FsmState<PlayerStateId>
    {
        protected readonly PlayerStateMachine Machine;
        protected PlayerContext Ctx;
        protected InputReader Input;
        protected Animator Anim;
        protected Rigidbody2D Rb;

        protected PlayerStateBase(PlayerStateMachine machine)
        {
            Machine = machine;
            Ctx = machine.Ctx;
            Input = Ctx.Input;
            Anim = Ctx.Anim;
            Rb = Ctx.Rb;
        }

        /// <summary>按方向翻转朝向，并写入 Ctx.Facing（Grounded / Air 共用）。</summary>
        protected void SetFacing(float dir)
        {
            if (Mathf.Abs(dir) < 0.01f) return;
            Ctx.Facing = dir > 0f ? 1 : -1;

            var s = Anim.transform.localScale;
            s.x = Mathf.Abs(s.x) * Ctx.Facing;
            Anim.transform.localScale = s;
        }

        /// <summary>
        /// 脚下失去地面（碰撞接触中断）→ 切 Air（Fall 入口，踩空坠落）。
        /// 贴地 / 攻击 / 落地等状态在 OnUpdate 第一行调用；返回 true 表示已切走，调用方要立即 return。
        /// </summary>
        protected bool CheckFell()
        {
            if (Ctx.Grounded) return false;

            Ctx.JumpEntry = JumpEntry.Fall;
            Machine.ChangeState(PlayerStateId.Air);
            return true;
        }
    }
}

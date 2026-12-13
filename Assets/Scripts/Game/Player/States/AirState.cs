using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 空中状态：起跳（上升）→ 顶点过渡 → 下落，三个阶段做在状态内部，不切 FSM。
    /// 入口标志 Ctx.JumpEntry：Ground（普通跳）/ Sprint（冲刺跳）/ Fall（踩空坠落，不播起跳）。
    ///
    /// 规则：重力积分；空中可操控（A/D 直接按地面速度设水平速度，冲刺跳用疾跑速度、普通跳用奔跑速度）；
    /// 下落中接触地面（碰撞回调置 Ctx.Grounded）→ 按「入口 + 下落时长」写 Ctx.LandKind，切 Land。
    /// </summary>
    public class AirState : PlayerStateBase
    {
        private enum Phase { Rise, ApexFall, Fall }

        private const float ApexFallTime = 0.25f; // 乔安娜_跳跃下落 片段时长（普通跳顶点过渡）

        private Phase     _phase;
        private float     _phaseTimer;
        private float     _fallTimer; // 下落累计时长（重落地判定）
        private JumpEntry _entry;
        private float     _airSpeed; // 空中水平速度 = 地面速度（冲刺跳=疾跑速度，普通跳=奔跑速度）

        public AirState(PlayerStateMachine machine) : base(machine) { }

        public override void OnEnter()
        {
            _entry = Ctx.JumpEntry;
            Ctx.JumpEntry = JumpEntry.Ground; // 消费后复位

            _phase      = Phase.Rise;
            _phaseTimer = 0f;
            _fallTimer  = 0f;

            // 空中水平速度 = 地面速度，由入口决定（单一参数，不再另设空中加速度/上限）
            _airSpeed = (_entry == JumpEntry.Sprint) ? Ctx.Move.SprintSpeed : Ctx.Move.RunSpeed;

            var v = Rb.linearVelocity;

            switch (_entry)
            {
                case JumpEntry.Sprint:
                    v.y = Ctx.Move.JumpVelocity; // 冲刺跳高度 = 普通跳，只是水平速度更大
                    Anim.Play(PlayerAnim.DashJump, 0, 0f);
                    break;

                case JumpEntry.Fall:
                    // 踩空：不带上升速度，直接进下落
                    _phase = Phase.Fall;
                    v.y = Mathf.Min(v.y, 0f);
                    Anim.Play(PlayerAnim.Fall, 0, 0f);
                    break;

                default: // Ground
                    v.y = Ctx.Move.JumpVelocity;
                    Anim.Play(PlayerAnim.Jump, 0, 0f);
                    break;
            }

            Rb.linearVelocity = v;
        }

        public override void OnUpdate()
        {
            var v = Rb.linearVelocity;

            // —— 重力 ——
            v.y += Ctx.Move.Gravity * Time.deltaTime;
            if (v.y < Ctx.Move.MaxFallSpeed) v.y = Ctx.Move.MaxFallSpeed;

            // —— 空中操控：A/D 直接按地面速度设水平速度（和地面移动一致，不设空中加速度/上限）——
            float axis = Input.MoveAxis.x;
            if (Mathf.Abs(axis) > 0.01f)
            {
                v.x = axis * _airSpeed;
                SetFacing(axis);
            }
            else
            {
                v.x = 0f;
            }

            // —— 阶段推进 ——
            switch (_phase)
            {
                case Phase.Rise:
                    if (v.y <= 0f)
                    {
                        if (_entry == JumpEntry.Sprint)
                        {
                            // 冲刺跳没有顶点过渡片段，直接进下落
                            _phase = Phase.Fall;
                            Anim.Play(PlayerAnim.DashFall, 0, 0f);
                        }
                        else
                        {
                            _phase      = Phase.ApexFall;
                            _phaseTimer = ApexFallTime;
                            Anim.Play(PlayerAnim.JumpFall, 0, 0f);
                        }
                    }
                    break;

                case Phase.ApexFall:
                    _phaseTimer -= Time.deltaTime;
                    if (_phaseTimer <= 0f)
                    {
                        _phase = Phase.Fall;
                        Anim.Play(PlayerAnim.Fall, 0, 0f);
                    }
                    break;

                case Phase.Fall:
                    _fallTimer += Time.deltaTime;
                    break;
            }

            // —— 落地：下落中接触地面 → 选落地动画 → Land ——
            if (v.y <= 0f && Ctx.Grounded)
            {
                v.y = 0f;
                Rb.linearVelocity = v;
                Ctx.LandKind = PickLandKind();
                Machine.ChangeState(PlayerStateId.Land);
                return;
            }

            Rb.linearVelocity = v;
        }

        private LandKind PickLandKind()
        {
            if (_entry == JumpEntry.Sprint) return LandKind.DashLand; // 冲刺跳一套
            return _fallTimer >= Ctx.Move.HeavyLandFallTime ? LandKind.HeavyLand : LandKind.Land;
        }
    }
}

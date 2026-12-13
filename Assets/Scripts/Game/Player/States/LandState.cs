using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 落地：锁全部输入，按动画时长把水平速度线性减到 0（减速位移），播完回 Ground。
    /// 动画按 Ctx.LandKind 选：普通落地 0.25s / 重落地 0.833s / 冲刺落地 1.083s。
    ///
    /// 不可打断 = 本状态不读任何输入；未来 Hurt / Dead 由外部直接强制 ChangeState（框架支持，不写死）。
    /// 重落地设计成砸地停住：进入瞬间速度归零，无滑动位移。
    /// </summary>
    public class LandState : GroundedState
    {
        private const float LandTime      = 0.25f;  // 乔安娜_落地
        private const float HeavyLandTime = 0.833f; // 乔安娜_重落地
        private const float DashLandTime  = 1.083f; // 乔安娜_冲刺落地

        private LandKind _kind;
        private float    _timer;
        private float    _duration;
        private float    _startVx; // 进入时的水平速度（减速位移用）

        public LandState(PlayerStateMachine machine) : base(machine) { }

        public override void OnEnter()
        {
            base.OnEnter();

            _kind = Ctx.LandKind;

            switch (_kind)
            {
                case LandKind.HeavyLand:
                    _duration = HeavyLandTime;
                    Anim.Play(PlayerAnim.HeavyLand, 0, 0f);
                    break;
                case LandKind.DashLand:
                    _duration = DashLandTime;
                    Anim.Play(PlayerAnim.DashLand, 0, 0f);
                    break;
                default:
                    _duration = LandTime;
                    Anim.Play(PlayerAnim.Land, 0, 0f);
                    break;
            }

            _timer   = _duration;
            _startVx = _kind == LandKind.HeavyLand ? 0f : Rb.linearVelocity.x;
        }

        public override void OnUpdate()
        {
            if (CheckFell()) return; // 落地滑行中滑出平台边缘 → 坠落

            _timer -= Time.deltaTime;

            if (_timer <= 0f)
            {
                Move(0f);
                Machine.ChangeState(PlayerStateId.Ground);
                return;
            }

            // 减速位移：从进入时的水平速度线性减到 0
            float t = 1f - _timer / _duration;
            Move(_startVx * (1f - t));
        }
    }
}

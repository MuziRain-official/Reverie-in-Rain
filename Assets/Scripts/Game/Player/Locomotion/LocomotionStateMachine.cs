using Reverie.Framework;

namespace Reverie.Game
{
    /// <summary>
    /// 运动层状态机：在地面与空中两条路径之间切换，并维护进入目标状态的请求数据。
    /// 子模式（站立/奔跑/疾跑/下蹲/落地、起跳/下落）由父状态内部推进。
    /// </summary>
    public class LocomotionStateMachine : FsmBase<LocomotionStateId>
    {
        public PlayerContext Ctx { get; }

        private readonly GroundedState _grounded;
        private readonly AirborneState _airborne;

        private JumpEntry _pendingJumpEntry = JumpEntry.Ground;
        private LandKind _pendingLandKind = LandKind.Land;
        private bool _hasPendingLanding;

        public LocomotionStateMachine(PlayerContext ctx)
        {
            Ctx = ctx;
            _grounded = new GroundedState(this);
            _airborne = new AirborneState(this);
            Register(LocomotionStateId.Grounded, _grounded);
            Register(LocomotionStateId.Airborne, _airborne);
        }

        /// <summary>进入空中路径，并指定起跳来源。</summary>
        public void EnterAir(JumpEntry entry)
        {
            _pendingJumpEntry = entry;
            ChangeState(LocomotionStateId.Airborne);
        }

        /// <summary>进入地面路径，并指定落地类型。</summary>
        public void EnterGround(LandKind kind)
        {
            _pendingLandKind = kind;
            _hasPendingLanding = true;
            ChangeState(LocomotionStateId.Grounded);
        }

        internal JumpEntry ConsumePendingJumpEntry()
        {
            var entry = _pendingJumpEntry;
            _pendingJumpEntry = JumpEntry.Ground;
            return entry;
        }

        internal bool ConsumePendingLanding(out LandKind kind)
        {
            kind = _pendingLandKind;
            if (!_hasPendingLanding) return false;
            _hasPendingLanding = false;
            return true;
        }

        /// <summary>当前地面子模式是否允许开始攻击。</summary>
        public bool CanStartCombat => Is(LocomotionStateId.Grounded) && _grounded.CanStartCombat;

        /// <summary>当前地面子模式是否允许开始冲刺。</summary>
        public bool CanStartDash => Is(LocomotionStateId.Grounded) && _grounded.CanStartDash;

        /// <summary>当前地面子模式是否允许直接开始滑铲。</summary>
        public bool CanStartSlide => Is(LocomotionStateId.Grounded) && _grounded.CanStartSlide;

        /// <summary>当前是否可以在下蹲保持阶段推杆触发滑铲。</summary>
        public bool CanSlideFromCrouch => Is(LocomotionStateId.Grounded) && _grounded.CanSlideFromCrouch;

        /// <summary>当前是否处于下蹲保持阶段。</summary>
        public bool IsCrouchHold => Is(LocomotionStateId.Grounded) && _grounded.IsCrouchHold;

        /// <summary>当前是否处于疾跑子模式。</summary>
        public bool IsSprintPhase => Is(LocomotionStateId.Grounded) && _grounded.IsSprintPhase;
    }
}

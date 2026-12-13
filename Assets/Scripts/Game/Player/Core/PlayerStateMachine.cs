using Reverie.Framework;

namespace Reverie.Game
{
    public class PlayerStateMachine : FsmBase<PlayerStateId>
    {
        public PlayerContext Ctx;

        public PlayerStateMachine(PlayerContext ctx)
        {
            Ctx = ctx;

            // v1 实现
            Register(PlayerStateId.Ground, new GroundState(this));
            Register(PlayerStateId.Dash,   new DashState(this));
            Register(PlayerStateId.Slide,  new SlideState(this));
            Register(PlayerStateId.Attack, new AttackState(this));
            Register(PlayerStateId.Crouch, new CrouchState(this));
            Register(PlayerStateId.Air,    new AirState(this));
            Register(PlayerStateId.Land,   new LandState(this));
            // 占位状态（Roll / WallSlide / Hurt / Dead 等）先不注册，
            // 枚举里已留位；后续实现时在这里补一行 Register 即可。
        }
    }
}

using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 空中路径：根据起跳来源播放普通或冲刺跳跃动画，处理上升、顶点过渡与下落阶段。
    /// 重力与垂直速度由 PlayerMotor 推进，空中水平速度直接取地面速度档位。
    /// </summary>
    public class AirborneState : LocomotionStateBase
    {
        private enum Phase
        {
            Rise,
            ApexFall,
            Fall,
        }

        private JumpEntry _entry;
        private Phase _phase;
        private float _phaseTimer;
        private float _fallTimer;
        private float _airSpeed;

        public AirborneState(LocomotionStateMachine machine) : base(machine) { }

        public override void OnEnter()
        {
            _entry = Machine.ConsumePendingJumpEntry();
            _phase = Phase.Rise;
            _phaseTimer = 0f;
            _fallTimer = 0f;

            _airSpeed = _entry == JumpEntry.Sprint
                ? Ctx.Config.Move.SprintSpeed
                : Ctx.Config.Move.RunSpeed;

            Ctx.Motor.GravityEnabled = true;

            switch (_entry)
            {
                case JumpEntry.Sprint:
                    Ctx.Motor.SetVertical(Ctx.Config.Jump.JumpVelocity);
                    Ctx.Animation.SetBase(PlayerAnim.DashJump, 1f, true);
                    break;

                case JumpEntry.Fall:
                    _phase = Phase.Fall;
                    Ctx.Motor.SetVertical(Mathf.Min(Ctx.Motor.VerticalVelocity, 0f));
                    Ctx.Animation.SetBase(PlayerAnim.Fall, 1f, true);
                    break;

                default:
                    Ctx.Motor.SetVertical(Ctx.Config.Jump.JumpVelocity);
                    Ctx.Animation.SetBase(PlayerAnim.Jump, 1f, true);
                    break;
            }
        }

        public override void OnUpdate()
        {
            float axis = Input.MoveAxis.x;
            if (Mathf.Abs(axis) > 0.01f)
            {
                Ctx.Motor.SetHorizontal(axis * _airSpeed);
                Ctx.SetFacing(axis);
            }
            else
            {
                Ctx.Motor.SetHorizontal(0f);
            }

            float verticalVelocity = Ctx.Motor.VerticalVelocity;

            switch (_phase)
            {
                case Phase.Rise:
                    if (verticalVelocity <= 0f)
                    {
                        if (_entry == JumpEntry.Sprint)
                        {
                            _phase = Phase.Fall;
                            Ctx.Animation.SetBase(PlayerAnim.DashFall, 1f, true);
                        }
                        else
                        {
                            _phase = Phase.ApexFall;
                            _phaseTimer = Ctx.Config.Air.ApexFallTime;
                            Ctx.Animation.SetBase(PlayerAnim.JumpFall, 1f, true);
                        }
                    }
                    break;

                case Phase.ApexFall:
                    _phaseTimer -= Time.deltaTime;
                    if (_phaseTimer <= 0f)
                    {
                        _phase = Phase.Fall;
                        Ctx.Animation.SetBase(PlayerAnim.Fall, 1f, true);
                    }
                    break;

                case Phase.Fall:
                    _fallTimer += Time.deltaTime;
                    break;
            }

            if (verticalVelocity <= 0f && Ctx.Grounded)
            {
                Ctx.Motor.SetVertical(0f);
                Machine.EnterGround(PickLandKind());
            }
        }

        private LandKind PickLandKind()
        {
            if (_entry == JumpEntry.Sprint)
                return LandKind.DashLand;

            return _fallTimer >= Ctx.Config.Air.HeavyLandFallTime
                ? LandKind.HeavyLand
                : LandKind.Land;
        }
    }
}

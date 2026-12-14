using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 地面路径：在状态内部维护 站立 / 奔跑 / 疾跑 / 下蹲 / 落地 五个子阶段。
    /// 负责地面水平运动、起跑与停步过渡、蹲姿循环和落地锁定；攻击、冲刺与滑铲由行为层处理。
    /// </summary>
    public class GroundedState : LocomotionStateBase
    {
        private enum Sub
        {
            Idle,
            Run,
            Sprint,
            Crouch,
            Landing,
        }

        private enum CrouchPhase
        {
            Enter,
            Hold,
            Exit,
        }

        private Sub _sub = Sub.Idle;
        private float _speed;
        private float _transTimer;
        private float _transDuration;
        private float _transFrom;
        private float _transTo;

        private CrouchPhase _crouchPhase;
        private float _crouchTimer;

        private LandKind _landKind;
        private float _landTimer;
        private float _landDuration;
        private float _landStartVelocity;

        public GroundedState(LocomotionStateMachine machine) : base(machine) { }

        /// <summary>站立、奔跑、疾跑以及下蹲保持阶段允许开始攻击。</summary>
        public bool CanStartCombat =>
            _sub == Sub.Idle || _sub == Sub.Run || _sub == Sub.Sprint ||
            (_sub == Sub.Crouch && _crouchPhase == CrouchPhase.Hold);

        /// <summary>站立、奔跑、疾跑阶段允许开始冲刺。</summary>
        public bool CanStartDash => _sub == Sub.Idle || _sub == Sub.Run || _sub == Sub.Sprint;

        /// <summary>站立、奔跑、疾跑阶段允许直接开始滑铲。</summary>
        public bool CanStartSlide => _sub == Sub.Idle || _sub == Sub.Run || _sub == Sub.Sprint;

        /// <summary>下蹲保持阶段允许通过推杆触发滑铲。</summary>
        public bool CanSlideFromCrouch => _sub == Sub.Crouch && _crouchPhase == CrouchPhase.Hold;

        /// <summary>当前是否处于下蹲保持阶段。</summary>
        public bool IsCrouchHold => _sub == Sub.Crouch && _crouchPhase == CrouchPhase.Hold;

        /// <summary>当前是否处于疾跑子模式。</summary>
        public bool IsSprintPhase => _sub == Sub.Sprint;

        public override void OnEnter()
        {
            Ctx.Motor.SetVertical(0f);
            Ctx.Motor.GravityEnabled = false;
            _speed = 0f;
            _transTimer = 0f;

            if (Machine.ConsumePendingLanding(out var kind))
            {
                EnterLanding(kind);
                return;
            }

            _sub = (Input.SprintHeld && Mathf.Abs(Input.MoveAxis.x) > 0.01f) ? Sub.Sprint : Sub.Idle;
            PlaySub();
        }

        public override void OnUpdate()
        {
            Ctx.Motor.SetVertical(0f);

            if (!Ctx.Grounded)
            {
                Machine.EnterAir(JumpEntry.Fall);
                return;
            }

            switch (_sub)
            {
                case Sub.Landing:
                    TickLanding();
                    return;
                case Sub.Crouch:
                    TickCrouch();
                    return;
            }

            float axis = Input.MoveAxis.x;
            bool moving = Mathf.Abs(axis) > 0.01f;
            int dir = axis >= 0f ? 1 : -1;

            if (Ctx.Action.IsNone && Input.JumpPressed)
            {
                var entry = _sub == Sub.Sprint ? JumpEntry.Sprint : JumpEntry.Ground;
                Machine.EnterAir(entry);
                return;
            }

            if (Input.CrouchHeld && !moving)
            {
                EnterCrouch();
                return;
            }

            Sub desired = !moving ? Sub.Idle : (Input.SprintHeld ? Sub.Sprint : Sub.Run);
            SetSub(desired, dir);
            TickSpeed(desired, dir);

            Ctx.Motor.SetHorizontal(_speed);
            Ctx.SetFacing(axis);
        }

        private void SetSub(Sub desired, int dir)
        {
            if (_sub == desired)
            {
                if (_transTimer > 0f && !Mathf.Approximately(_transTo, TargetSpeed(_sub, dir)))
                    PlaySub();
                return;
            }

            var previous = _sub;
            _sub = desired;

            switch (previous)
            {
                case Sub.Idle:
                    if (desired == Sub.Run)
                        StartTransition(PlayerAnim.RunStart, 0f, TargetSpeed(Sub.Run, dir),
                            Ctx.Config.Move.RunStartTime, 1f);
                    else
                        PlaySub();
                    break;

                case Sub.Run:
                    if (desired == Sub.Idle)
                        StartTransition(PlayerAnim.RunStop, _speed, 0f,
                            Ctx.Config.Move.RunStopTime, Ctx.Config.Move.StopRunAnimSpeed);
                    else
                        PlaySub();
                    break;

                case Sub.Sprint:
                    if (desired == Sub.Idle)
                        StartTransition(PlayerAnim.SprintStop, _speed, 0f,
                            Ctx.Config.Move.SprintStopTime, Ctx.Config.Move.StopRunAnimSpeed);
                    else
                        PlaySub();
                    break;

                default:
                    PlaySub();
                    break;
            }
        }

        private void TickSpeed(Sub desired, int dir)
        {
            if (_transTimer > 0f)
            {
                _transTimer -= Time.deltaTime;
                float t = _transTimer <= 0f ? 1f : 1f - _transTimer / _transDuration;
                _speed = Mathf.Lerp(_transFrom, _transTo, t);
                if (_transTimer <= 0f)
                {
                    _transTimer = 0f;
                    _speed = _transTo;
                    PlaySub();
                }
                return;
            }

            _speed = TargetSpeed(desired, dir);
        }

        private float TargetSpeed(Sub sub, int dir)
        {
            switch (sub)
            {
                case Sub.Run:
                    return Ctx.Config.Move.RunSpeed * dir;
                case Sub.Sprint:
                    return Ctx.Config.Move.SprintSpeed * dir;
                default:
                    return 0f;
            }
        }

        private void StartTransition(string animName, float from, float to, float clipTime, float animSpeed)
        {
            Ctx.Animation.SetBase(animName, animSpeed, true);

            _transFrom = from;
            _transTo = to;
            _transDuration = clipTime / animSpeed;
            _transTimer = _transDuration;
            _speed = from;
        }

        private void PlaySub()
        {
            _transTimer = 0f;

            switch (_sub)
            {
                case Sub.Idle:
                    Ctx.Animation.SetBase(PlayerAnim.Idle, 1f, true);
                    break;
                case Sub.Run:
                    Ctx.Animation.SetBase(PlayerAnim.Run, 1f, true);
                    break;
                case Sub.Sprint:
                    Ctx.Animation.SetBase(PlayerAnim.Sprint, 1f, true);
                    break;
            }
        }

        private void EnterCrouch()
        {
            _sub = Sub.Crouch;
            _crouchPhase = CrouchPhase.Enter;
            _crouchTimer = Ctx.Config.Crouch.EnterTime;
            _transTimer = 0f;
            _speed = 0f;
            Ctx.Motor.SetHorizontal(0f);
            Ctx.Animation.SetBase(PlayerAnim.Crouch, 1f, true);
        }

        private void TickCrouch()
        {
            Ctx.Motor.SetHorizontal(0f);

            switch (_crouchPhase)
            {
                case CrouchPhase.Enter:
                    _crouchTimer -= Time.deltaTime;
                    if (_crouchTimer <= 0f)
                    {
                        _crouchPhase = CrouchPhase.Hold;
                        Ctx.Animation.SetBase(PlayerAnim.CrouchHold, 1f, true);
                    }
                    break;

                case CrouchPhase.Hold:
                    if (!Input.CrouchHeld)
                    {
                        _crouchPhase = CrouchPhase.Exit;
                        _crouchTimer = Ctx.Config.Crouch.ExitTime;
                        Ctx.Animation.SetBase(PlayerAnim.CrouchUp, 1f, true);
                    }
                    break;

                case CrouchPhase.Exit:
                    _crouchTimer -= Time.deltaTime;
                    if (_crouchTimer <= 0f)
                        ExitLockedPhase();
                    break;
            }
        }

        private void EnterLanding(LandKind kind)
        {
            _sub = Sub.Landing;
            ApplyLandingKind(kind);
            _transTimer = 0f;
            _speed = 0f;
        }

        private void ApplyLandingKind(LandKind kind)
        {
            _landKind = kind;

            switch (kind)
            {
                case LandKind.HeavyLand:
                    _landDuration = Ctx.Config.Air.HeavyLandDuration;
                    Ctx.Animation.SetBase(PlayerAnim.HeavyLand, 1f, true);
                    break;
                case LandKind.DashLand:
                    _landDuration = Ctx.Config.Air.DashLandDuration;
                    Ctx.Animation.SetBase(PlayerAnim.DashLand, 1f, true);
                    break;
                default:
                    _landDuration = Ctx.Config.Air.LandDuration;
                    Ctx.Animation.SetBase(PlayerAnim.Land, 1f, true);
                    break;
            }

            _landTimer = _landDuration;
            _landStartVelocity = kind == LandKind.HeavyLand ? 0f : Ctx.Motor.HorizontalVelocity;
        }

        private void TickLanding()
        {
            _landTimer -= Time.deltaTime;

            if (_landTimer <= 0f)
            {
                Ctx.Motor.SetHorizontal(0f);
                ExitLockedPhase();
                return;
            }

            float t = 1f - _landTimer / _landDuration;
            Ctx.Motor.SetHorizontal(_landStartVelocity * (1f - t));
        }

        private void ExitLockedPhase()
        {
            _sub = (Input.SprintHeld && Mathf.Abs(Input.MoveAxis.x) > 0.01f) ? Sub.Sprint : Sub.Idle;
            _transTimer = 0f;
            _speed = 0f;
            PlaySub();
        }
    }
}

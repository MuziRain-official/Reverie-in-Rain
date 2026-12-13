using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 地面状态：站立 / 奔跑 / 疾跑 合一，移动过渡（起跑加速、停步减速）做在状态内部。
    ///
    /// 派生关系（代码即派生表，不做 SO）：
    ///   攻击键              → Attack（疾跑中按 → AttackEntry.Sprint 冲刺攻击）
    ///   跳跃键              → Air（疾跑中 → JumpEntry.Sprint 冲刺跳；其余 → Ground 普通跳）
    ///   移动中按 Ctrl（边沿）→ Slide；静止按住 Ctrl → Crouch
    ///   Shift 按下（边沿）  → Dash
    ///
    /// 子模式过渡：
    ///   待机 → 奔跑：起跑加速（乔安娜_起跑，RunStartTime 内 0 → 奔跑速度）
    ///   奔跑 → 待机：奔跑停步（乔安娜_奔跑停步，RunStopTime 内 → 0，有位移）
    ///   疾跑 → 待机：疾跑停步（乔安娜_疾跑停步，SprintStopTime 内 → 0，有位移）
    ///   奔跑 ⇄ 疾跑：直接切（没有对应动画）
    /// 过渡非锁定：期间输入照常读取，可被任何派生打断。
    /// 停步播放倍率 = Move.StopRunAnimSpeed，等待时长按同倍率缩短，视觉更快且无尾帧停顿。
    /// </summary>
    public class GroundState : GroundedState
    {
        private enum Sub { Idle, Run, Sprint }

        private Sub   _sub;
        private float _speed;      // 当前水平速度（带符号）
        private float _transTimer; // 速度过渡剩余时间（0 = 无过渡）
        private float _transDur;
        private float _transFrom;
        private float _transTo;

        public GroundState(PlayerStateMachine machine) : base(machine) { }

        public override void OnEnter()
        {
            base.OnEnter();

            _speed      = 0f;
            _transTimer = 0f;

            // 从 Dash 回来时如果 Shift 仍按住且仍在移动 → 直接进疾跑子模式，不闪一帧待机
            _sub = (Input.SprintHeld && Mathf.Abs(Input.MoveAxis.x) > 0.01f)
                ? Sub.Sprint
                : Sub.Idle;
            PlaySub();
        }

        public override void OnUpdate()
        {
            if (CheckFell()) return;

            // 攻击：地面入口 → 轻1；疾跑中按 → 冲刺攻击（AttackEntry.Sprint）
            if (Input.AttackPressed)
            {
                Ctx.AttackEntry = (Input.SprintHeld && Mathf.Abs(Input.MoveAxis.x) > 0.01f)
                    ? AttackEntry.Sprint
                    : AttackEntry.Ground;
                Machine.ChangeState(PlayerStateId.Attack);
                return;
            }

            // 跳跃：疾跑中起跳 → 冲刺跳一套，否则普通跳一套
            if (Input.JumpPressed)
            {
                Ctx.JumpEntry = (_sub == Sub.Sprint)
                    ? JumpEntry.Sprint
                    : JumpEntry.Ground;
                Machine.ChangeState(PlayerStateId.Air);
                return;
            }

            float axis   = Input.MoveAxis.x;
            bool  moving = Mathf.Abs(axis) > 0.01f;
            int   dir    = axis > 0f ? 1 : -1;

            // 下蹲：移动中按 Ctrl（边沿）→ 滑铲；静止按住 Ctrl → 下蹲。
            if (Input.CrouchPressed && moving)
            {
                Machine.ChangeState(PlayerStateId.Slide);
                return;
            }
            if (Input.CrouchHeld && !moving)
            {
                Machine.ChangeState(PlayerStateId.Crouch);
                return;
            }

            // 冲刺：Shift 按下（边沿触发，一按一次）
            if (Input.SprintPressed)
            {
                Machine.ChangeState(PlayerStateId.Dash);
                return;
            }

            Sub desired = !moving ? Sub.Idle : (Input.SprintHeld ? Sub.Sprint : Sub.Run);
            SetSub(desired, dir);

            // 速度：过渡中按曲线推进，否则直接锁到目标速度
            if (_transTimer > 0f)
            {
                _transTimer -= Time.deltaTime;
                float t = _transTimer <= 0f ? 1f : 1f - _transTimer / _transDur;
                _speed = Mathf.Lerp(_transFrom, _transTo, t);
                if (_transTimer <= 0f)
                {
                    _transTimer = 0f;
                    _speed = _transTo;
                    PlaySub(); // 起跑结束 → 奔跑循环；停步结束 → 待机
                }
            }
            else
            {
                _speed = TargetSpeed(_sub, dir);
            }

            Move(_speed);
            SetFacing(_speed);
        }

        public override void OnExit()
        {
            Anim.speed = 1f; // 停步可能被攻击/跳跃等打断，离开时恢复动画速度
        }

        private float TargetSpeed(Sub sub, int dir)
        {
            switch (sub)
            {
                case Sub.Run:    return Ctx.Move.RunSpeed    * dir;
                case Sub.Sprint: return Ctx.Move.SprintSpeed * dir;
                default:         return 0f;
            }
        }

        private void SetSub(Sub desired, int dir)
        {
            if (_sub == desired)
            {
                // 过渡目标速度与当前子模式目标速度不一致（如停步中重新推摇杆）→ 取消过渡，直接锁到目标速度
                if (_transTimer > 0f && !Mathf.Approximately(_transTo, TargetSpeed(_sub, dir)))
                    PlaySub();
                return;
            }

            var prev = _sub;
            _sub = desired;

            switch (prev)
            {
                case Sub.Idle: // → 奔跑：起跑加速；→ 疾跑：直接切
                    if (desired == Sub.Run)
                        StartTrans(PlayerAnim.RunStart, 0f, TargetSpeed(Sub.Run, dir), Ctx.Move.RunStartTime, 1f);
                    else
                        PlaySub();
                    break;

                case Sub.Run: // → 待机：奔跑停步；→ 疾跑：直接切
                    if (desired == Sub.Idle)
                        StartTrans(PlayerAnim.RunStop, _speed, 0f, Ctx.Move.RunStopTime, Ctx.Move.StopRunAnimSpeed);
                    else
                        PlaySub();
                    break;

                case Sub.Sprint: // → 待机：疾跑停步；→ 奔跑：直接切
                    if (desired == Sub.Idle)
                        StartTrans(PlayerAnim.SprintStop, _speed, 0f, Ctx.Move.SprintStopTime, Ctx.Move.StopRunAnimSpeed);
                    else
                        PlaySub();
                    break;
            }
        }

        /// <summary>开始一次速度过渡：动画按倍率播放，速度曲线时长同步（片段时长 / 倍率）。</summary>
        private void StartTrans(string animName, float from, float to, float clipTime, float animSpeed)
        {
            Anim.speed = animSpeed;
            Anim.Play(animName, 0, 0f);

            _transFrom  = from;
            _transTo    = to;
            _transDur   = clipTime / animSpeed;
            _transTimer = _transDur;
            _speed      = from;
        }

        private void PlaySub()
        {
            _transTimer = 0f;
            Anim.speed  = 1f; // 停步等倍率只在过渡期间生效

            switch (_sub)
            {
                case Sub.Idle:   Anim.Play(PlayerAnim.Idle,   0, 0f); break;
                case Sub.Run:    Anim.Play(PlayerAnim.Run,    0, 0f); break;
                case Sub.Sprint: Anim.Play(PlayerAnim.Sprint, 0, 0f); break;
            }
        }
    }
}

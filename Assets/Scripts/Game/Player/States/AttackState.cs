using UnityEngine;

namespace Reverie.Game
{
    public class AttackState : PlayerStateBase
    {
        private AttackRunner _runner;
        private AttackEntry  _entry;

        // 攻击位移（疾跑攻击前冲）：moveVelocity 起步、时长内线性衰减到 0，和停步减速一致
        private AttackDefinition _moveDef;  // 正在做位移的那一招（派生切换时重置）
        private float _moveFrom;            // 位移起始速度（带朝向）
        private float _moveTime;            // 剩余位移时长（0 = 无位移）
        private float _moveDur;             // 位移总时长

        public AttackState(PlayerStateMachine machine) : base(machine) { }

        public override void OnEnter()
        {
            // 按入口取第一招：下蹲进入 → 下蹲攻击；默认地面 → 轻1。取完立即复位，防脏值带到下一次。
            _entry = Ctx.AttackEntry;
            var firstAttack = AttackTable.EntryFor(Ctx.AttackEntry);
            Ctx.AttackEntry = AttackEntry.Ground;

            if (firstAttack == null)
            {
                Debug.LogError("攻击资源缺失：入口招式没找到，取消进入攻击状态。");
                Machine.ChangeState(PlayerStateId.Ground);
                return;
            }

            _runner = new AttackRunner(Ctx);
            _runner.Begin(firstAttack);

            BeginMove(firstAttack); // 招式声明 canMove 时按 moveVelocity 前冲
        }

        public override void OnUpdate()
        {
            if (CheckFell()) return; // 攻击中踩出平台边缘 → 坠落

            // 派生到新招式 → 按新招式位移配置重置（疾跑攻击单式无派生，此路径暂不触发）
            var cur = _runner.Current;
            if (cur != null && cur != _moveDef)
                BeginMove(cur);
            TickMove();

            if (_runner.Tick(Time.deltaTime))
                return;

            // 下蹲攻击结束时仍按着 Ctrl → 直接回蹲姿保持（跳过压入和站姿帧）；否则回地面。
            if (_entry == AttackEntry.Crouch && Input.CrouchHeld)
            {
                CrouchState.ResumeHold = true;
                Machine.ChangeState(PlayerStateId.Crouch);
            }
            else
            {
                Machine.ChangeState(PlayerStateId.Ground);
            }
        }

        /// <summary>按招式位移配置启动/重置位移。</summary>
        private void BeginMove(AttackDefinition def)
        {
            _moveDef  = def;
            _moveFrom = 0f;
            _moveTime = 0f;
            _moveDur  = 0f;

            if (def != null && def.canMove)
            {
                _moveFrom = def.moveVelocity.x * Ctx.Facing;
                _moveTime = def.duration;
                _moveDur  = def.duration;
            }
            ApplyMove();
        }

        /// <summary>每帧推进位移：剩余时长内线性衰减到 0。</summary>
        private void TickMove()
        {
            if (_moveTime <= 0f) return;
            _moveTime -= Time.deltaTime;
            ApplyMove();
        }

        private void ApplyMove()
        {
            float vx = _moveTime > 0f ? _moveFrom * Mathf.Clamp01(_moveTime / _moveDur) : 0f;
            var v = Rb.linearVelocity;
            v.x = vx;
            Rb.linearVelocity = v;
        }

        public override void OnExit()
        {
            Anim.speed = 1f; // 恢复动画速度（招式可能设了 animSpeed 倍率）
            _runner = null;
        }
    }
}

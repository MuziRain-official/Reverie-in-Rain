using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 战斗行为：驱动 AttackRunner 推进招式时间轴与派生，并按招式配置限制水平移动。
    /// 招式结束后回到行为层 None，基础运动动画由当前运动层路径继续提供。
    /// </summary>
    public class CombatState : ActionStateBase
    {
        private AttackEntry _entry;
        private AttackDefinition _moveDefinition;
        private float _moveFrom;
        private float _moveTime;
        private float _moveDuration;

        public CombatState(ActionStateMachine machine) : base(machine) { }

        public override void OnEnter()
        {
            _entry = Ctx.PendingAttackEntry;
            Ctx.PendingAttackEntry = AttackEntry.Ground;

            var firstAttack = AttackTable.EntryFor(_entry);
            if (firstAttack == null)
            {
                Debug.LogError("攻击资源缺失：入口招式未找到，取消进入战斗状态。");
                Machine.ChangeState(ActionStateId.None);
                return;
            }

            Ctx.InputBuffer.TryConsume(InputCommand.Attack, firstAttack.inputBuffer, Time.time);

            _moveDefinition = null;
            _moveFrom = 0f;
            _moveTime = 0f;
            _moveDuration = 0f;

            Ctx.AttackRunner.Begin(firstAttack);
            BeginMove(firstAttack);
        }

        public override void OnUpdate()
        {
            if (!Ctx.Grounded)
            {
                Machine.ChangeState(ActionStateId.None);
                return;
            }

            var current = Ctx.AttackRunner.Current;
            if (current != null && current != _moveDefinition)
                BeginMove(current);

            TickMove(Time.deltaTime);

            if (!Ctx.AttackRunner.Tick(Time.deltaTime))
                Machine.ChangeState(ActionStateId.None);
        }

        public override void OnExit()
        {
            Ctx.AttackRunner.Stop();
            Ctx.Animation.ClearAction();
        }

        private void BeginMove(AttackDefinition definition)
        {
            _moveDefinition = definition;
            _moveFrom = 0f;
            _moveTime = 0f;
            _moveDuration = 0f;

            if (definition != null && definition.canMove)
            {
                _moveFrom = definition.moveVelocity.x * Ctx.Facing;
                _moveTime = definition.duration;
                _moveDuration = definition.duration;
            }

            ApplyMove();
        }

        private void TickMove(float dt)
        {
            if (_moveTime <= 0f) return;

            _moveTime -= dt;
            ApplyMove();
        }

        private void ApplyMove()
        {
            float velocity = _moveTime > 0f && _moveDuration > 0f
                ? _moveFrom * Mathf.Clamp01(_moveTime / _moveDuration)
                : 0f;
            Ctx.Motor.SetHorizontal(velocity);
        }
    }
}

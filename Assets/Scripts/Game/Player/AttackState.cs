using UnityEngine;

namespace Reverie.Game
{
    public class AttackState : PlayerStateBase
    {
        private AttackRunner _runner;

        public AttackState(PlayerStateMachine machine) : base(machine) { }

        public override void OnEnter()
        {
            var v = Rb.linearVelocity;
            v.x = 0f;
            Rb.linearVelocity = v;

            var firstAttack = AttackTable.Light1;
            if (firstAttack == null)
            {
                Debug.LogError("攻击资源缺失：Resources/Combat/Attacks/Light_1.asset 没找到，取消进入攻击状态。");
                Machine.ChangeState(PlayerStateId.Ground_Idle);
                return;
            }

            _runner = new AttackRunner(Ctx);
            _runner.Begin(firstAttack);
        }

        public override void OnUpdate()
        {
            if (!_runner.Tick(Time.deltaTime))
                Machine.ChangeState(PlayerStateId.Ground_Idle);
        }

        public override void OnExit()
        {
            _runner = null;
        }
    }
}

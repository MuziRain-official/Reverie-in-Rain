using UnityEngine;

namespace Reverie.Game
{
    public class MoveState : GroundState
    {
        private int _stage;   // 0=起跑 1=奔跑 2=停跑

        public MoveState(PlayerStateMachine machine) : base(machine) { }

        public override void OnEnter()
        {
            base.OnEnter();

            _stage = 0;
            Anim.Play(PlayerAnim.Move1, 0, 0f);
            Move(Ctx.MoveSpeed);
        }

        public override void OnUpdate()
        {
            if (Input.AttackPressed)
            {
                Machine.ChangeState(PlayerStateId.Attack);
                return;
            }

            bool finished = Anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f;

            switch (_stage)
            {
                case 0:                             // 起跑
                    Move(Ctx.MoveSpeed);
                    if (finished)
                    {
                        _stage = 1;
                        Anim.Play(PlayerAnim.Move2, 0, 0f);
                    }
                    break;

                case 1:                             // 奔跑（循环）
                    if (Input.MoveAxis.x == 0f)
                    {
                        _stage = 2;
                        Anim.Play(PlayerAnim.Move3, 0, 0f);
                        Move(0f);
                        return;
                    }
                    Move(Ctx.MoveSpeed);
                    break;

                case 2:                             // 停跑
                    Move(0f);
                    if (finished)
                        Machine.ChangeState(PlayerStateId.Ground_Idle);
                    break;
            }
        }
    }
}

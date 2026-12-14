using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 行为层空闲状态：根据运动层当前阶段与输入决定启动攻击、冲刺或滑铲。
    /// 所有动作请求都在此解析，运动层不直接切换行为层状态。
    /// </summary>
    public class ActionNoneState : ActionStateBase
    {
        private bool _previousMoving;

        public ActionNoneState(ActionStateMachine machine) : base(machine) { }

        public override void OnEnter()
        {
            _previousMoving = Mathf.Abs(Input.MoveAxis.x) > 0.01f;
        }

        public override void OnUpdate()
        {
            if (!Input.Enabled)
            {
                _previousMoving = false;
                return;
            }

            bool moving = Mathf.Abs(Input.MoveAxis.x) > 0.01f;

            if (Input.AttackPressed && Ctx.Locomotion.CanStartCombat)
            {
                Ctx.PendingAttackEntry = ResolveAttackEntry();
                Machine.ChangeState(ActionStateId.Combat);
                return;
            }

            if (Input.SprintPressed && Ctx.Locomotion.CanStartDash)
            {
                Machine.ChangeState(ActionStateId.Dash);
                return;
            }

            if (Input.CrouchPressed && moving && Ctx.Locomotion.CanStartSlide)
            {
                Machine.ChangeState(ActionStateId.Slide);
                return;
            }

            if (Ctx.Locomotion.CanSlideFromCrouch && moving && !_previousMoving)
            {
                Machine.ChangeState(ActionStateId.Slide);
                return;
            }

            _previousMoving = moving;
        }

        private AttackEntry ResolveAttackEntry()
        {
            if (Ctx.Locomotion.IsCrouchHold)
                return AttackEntry.Crouch;

            if (Ctx.Locomotion.IsSprintPhase)
                return AttackEntry.Sprint;

            return AttackEntry.Ground;
        }
    }
}

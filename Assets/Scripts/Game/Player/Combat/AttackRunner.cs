using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 攻击执行器：按逻辑时间推进招式、消费输入缓冲并处理连招派生。
    /// 招式表现通过 PlayerAnimationDriver 的行为层提交，不直接操作 Animator。
    /// </summary>
    public class AttackRunner
    {
        private readonly PlayerContext _ctx;

        private AttackDefinition _current;
        private float _time;

        public AttackDefinition Current => _current;

        public AttackRunner(PlayerContext ctx)
        {
            _ctx = ctx;
        }

        /// <summary>开始执行指定招式并重置时间轴。</summary>
        public void Begin(AttackDefinition start)
        {
            Play(start);
        }

        /// <summary>结束当前招式执行，清空当前招式引用。</summary>
        public void Stop()
        {
            _current = null;
            _time = 0f;
        }

        /// <summary>推进一帧；返回 false 表示当前招式已结束且没有派生。</summary>
        public bool Tick(float dt)
        {
            if (_current == null) return false;

            _time += dt;

            if (TryAdvance()) return true;
            return _time < _current.duration;
        }

        private void Play(AttackDefinition definition)
        {
            _current = definition;
            _time = 0f;
            _ctx.Animation.SetAction(definition.stateName, definition.animSpeed, true);
        }

        private bool TryAdvance()
        {
            if (_current.transitions == null) return false;
            if (_time < _current.cancelTime) return false;

            for (int i = 0; i < _current.transitions.Length; i++)
            {
                var transition = _current.transitions[i];
                if (transition == null || transition.nextAttack == null) continue;
                if (!TryMapCommand(transition.input, out var command)) continue;

                if (_ctx.InputBuffer.TryConsume(command, _current.inputBuffer, Time.time))
                {
                    Play(transition.nextAttack);
                    return true;
                }
            }

            return false;
        }

        private static bool TryMapCommand(AttackInput input, out InputCommand command)
        {
            switch (input)
            {
                case AttackInput.Light:
                    command = InputCommand.Attack;
                    return true;
                default:
                    command = default;
                    return false;
            }
        }
    }
}

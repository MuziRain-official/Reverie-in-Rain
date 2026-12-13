using System.Collections.Generic;
using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 攻击执行器：推进时间、收输入、判派生、吐「我完了」。
    ///
    /// 它不认识状态机，只负责把一招播好、在该派生的时候派生。
    /// 由 AttackState 持有，回 Idle 时 AttackState 会丢弃它（下次重新 new）。
    ///
    /// 时间以「这一招播了多久」为准（_time 自己累加），不读 Animator 的
    /// normalizedTime —— 后者受 Animator.speed 影响，手感调到一半改 speed 会一起变。
    /// </summary>
    public class AttackRunner
    {
        private struct BufferedInput
        {
            public AttackInput Id;
            public float       Time;   // 按下时，当前这一招已经播了多久
        }

        private readonly PlayerContext _ctx;
        private readonly List<BufferedInput> _buffer = new List<BufferedInput>();

        private AttackDefinition _current;
        private float            _time;

        public AttackDefinition Current => _current;

        public AttackRunner(PlayerContext ctx)
        {
            _ctx = ctx;
        }

        /// <summary>从 Idle 进入攻击时调用：清空缓冲，播第一招。</summary>
        public void Begin(AttackDefinition start)
        {
            _buffer.Clear();
            Play(start);
        }

        /// <summary>每帧推进。返回 false 表示这一招已结束、且没有后续，应该回 Idle。</summary>
        public bool Tick(float dt)
        {
            if (_current == null) return false;

            _time += dt;

            ReadInput();
            ExpireBuffer();

            if (TryAdvance()) return true;   // 派生成功，继续
            return _time < _current.duration; // 没派生：播完就结束
        }

        private void Play(AttackDefinition def)
        {
            _current = def;
            _time    = 0f;

            _ctx.Anim.Play(def.stateName, 0, 0f);
            _ctx.Anim.speed = def.animSpeed; // 视觉倍率；逻辑时间（_time/duration）不受它影响

            // 时长用表里写死的值，不回读 Animator。
            // Animator.Play() 只是请求切换，GetCurrentAnimatorStateInfo 下一帧才更新，
            // 在这里读 length 拿到的是上一个状态的时长。
        }

        private void ReadInput()
        {
            if (_ctx.Input == null) return;
            if (!_ctx.Input.AttackPressed) return;

            _buffer.Add(new BufferedInput { Id = AttackInput.Light, Time = _time });
        }

        private void ExpireBuffer()
        {
            if (_buffer.Count == 0) return;

            float keep = _current.inputBuffer;
            int   i    = 0;
            while (i < _buffer.Count && _time - _buffer[i].Time > keep) i++;
            if (i > 0) _buffer.RemoveRange(0, i);
        }

        /// <summary>过了 cancelTime 且缓冲里有可用输入 → 消费掉并播下一招。</summary>
        private bool TryAdvance()
        {
            if (_current.transitions == null) return false;
            if (_time < _current.cancelTime)  return false;

            for (int t = 0; t < _current.transitions.Length; t++)
            {
                var tr = _current.transitions[t];
                if (tr == null || tr.nextAttack == null) continue;

                // 从最近一次输入倒着找：同一时刻多键按下时，后按的优先
                for (int b = _buffer.Count - 1; b >= 0; b--)
                {
                    if (_buffer[b].Id != tr.input) continue;

                    _buffer.RemoveAt(b);
                    Play(tr.nextAttack);
                    return true;
                }
            }
            return false;
        }
    }
}

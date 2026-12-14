using System.Collections.Generic;

namespace Reverie.Game
{
    /// <summary>离散输入命令类型。</summary>
    public enum InputCommand
    {
        Attack,
        Jump,
        Dash,
        Slide,
    }

    /// <summary>
    /// 输入缓冲：记录带时间戳的离散按键，供动作在窗口内消费。
    /// 连续方向输入不进入缓冲，由 PlayerInput 每帧提供最新值。
    /// </summary>
    public class InputBuffer
    {
        private struct Entry
        {
            public InputCommand Command;
            public float Time;
        }

        private const float MaxAge = 1f;

        private readonly List<Entry> _entries = new List<Entry>();

        /// <summary>记录一次按下事件。</summary>
        public void Record(InputCommand command, float time)
        {
            Prune(time);
            _entries.Add(new Entry { Command = command, Time = time });
        }

        /// <summary>在 maxAge 时间窗内消费一条指定输入；成功时移除该记录并返回 true。</summary>
        public bool TryConsume(InputCommand command, float maxAge, float now)
        {
            Prune(now);
            for (int i = _entries.Count - 1; i >= 0; i--)
            {
                var entry = _entries[i];
                if (entry.Command != command) continue;
                if (now - entry.Time > maxAge) continue;

                _entries.RemoveAt(i);
                return true;
            }
            return false;
        }

        /// <summary>清空全部缓冲。</summary>
        public void Clear()
        {
            _entries.Clear();
        }

        private void Prune(float now)
        {
            for (int i = _entries.Count - 1; i >= 0; i--)
            {
                if (now - _entries[i].Time > MaxAge)
                    _entries.RemoveAt(i);
            }
        }
    }
}

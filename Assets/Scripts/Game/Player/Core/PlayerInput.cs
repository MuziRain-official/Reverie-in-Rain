using Reverie.Framework;
using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 玩家输入视图：从 InputReader 采样并受控制层开关约束。
    /// 采样时同步把离散按键写入 InputBuffer；控制层禁止输入时所有逻辑输入清零。
    /// </summary>
    public class PlayerInput
    {
        private readonly InputReader _source;
        private readonly InputBuffer _buffer;

        public bool Enabled { get; set; } = true;

        public Vector2 MoveAxis { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool JumpHeld { get; private set; }
        public bool AttackPressed { get; private set; }
        public bool SprintPressed { get; private set; }
        public bool SprintHeld { get; private set; }
        public bool CrouchPressed { get; private set; }
        public bool CrouchHeld { get; private set; }

        public PlayerInput(InputReader source, InputBuffer buffer)
        {
            _source = source;
            _buffer = buffer;
        }

        /// <summary>每帧采样一次输入快照；禁止输入时只保留全零状态。</summary>
        public void Sample()
        {
            if (!Enabled)
            {
                Clear();
                return;
            }

            MoveAxis = _source.MoveAxis;
            JumpPressed = _source.JumpPressed;
            JumpHeld = _source.JumpHeld;
            AttackPressed = _source.AttackPressed;
            SprintPressed = _source.SprintPressed;
            SprintHeld = _source.SprintHeld;
            CrouchPressed = _source.CrouchPressed;
            CrouchHeld = _source.CrouchHeld;

            float now = Time.time;
            if (AttackPressed) _buffer.Record(InputCommand.Attack, now);
            if (JumpPressed) _buffer.Record(InputCommand.Jump, now);
            if (SprintPressed) _buffer.Record(InputCommand.Dash, now);
            if (CrouchPressed) _buffer.Record(InputCommand.Slide, now);
        }

        private void Clear()
        {
            MoveAxis = Vector2.zero;
            JumpPressed = false;
            JumpHeld = false;
            AttackPressed = false;
            SprintPressed = false;
            SprintHeld = false;
            CrouchPressed = false;
            CrouchHeld = false;
        }
    }
}

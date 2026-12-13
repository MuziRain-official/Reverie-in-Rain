using UnityEngine;
using UnityEngine.InputSystem;

namespace Reverie.Framework
{
    /// <summary>
    /// 输入：封装 project-wide Input Actions，业务只读逻辑动作，不直接碰 InputAction。
    ///
    ///   Vector2 move = InputReader.Instance.MoveAxis;       // 移动轴，-1 ~ 1
    ///   bool jump    = InputReader.Instance.JumpPressed;    // 本帧是否按下跳跃
    ///   bool sprint  = InputReader.Instance.SprintHeld;     // Shift：疾跑 / 冲刺
    ///   bool crouch  = InputReader.Instance.CrouchPressed;  // Ctrl：滑铲 / 下蹲
    ///   InputReader.Instance.Lock();
    ///
    /// 动作配置在 Assets/InputSystem_Actions.inputactions 的 Player 表里。
    /// </summary>
    public class InputReader : Singleton<InputReader>
    {
        private const string MoveAction   = "Player/Move";
        private const string JumpAction   = "Player/Jump";
        private const string AttackAction = "Player/Attack";
        private const string SprintAction = "Player/Sprint";
        private const string CrouchAction = "Player/Crouch";

        private InputAction _move;
        private InputAction _jump;
        private InputAction _attack;
        private InputAction _sprint;
        private InputAction _crouch;

        // 锁定层数：多个系统可能同时锁输入（过场 + 暂停），全部解锁后才恢复
        private int _lockCount;

        public bool Locked => _lockCount > 0;

        public Vector2 MoveAxis => Locked ? Vector2.zero : _move.ReadValue<Vector2>();

        // 跳跃不受锁影响：标题页要锁住移动，但仍要能按跳跃键开始游戏
        public bool JumpPressed => _jump.WasPressedThisFrame();
        public bool JumpHeld    => _jump.IsPressed();

        // 攻击 / 冲刺 / 下蹲 受锁影响：过场 / 暂停时不该打出刀或冲刺
        public bool AttackPressed => !Locked && _attack.WasPressedThisFrame();

        public bool SprintPressed => !Locked && _sprint.WasPressedThisFrame();
        public bool SprintHeld    => !Locked && _sprint.IsPressed();

        public bool CrouchPressed => !Locked && _crouch.WasPressedThisFrame();
        public bool CrouchHeld    => !Locked && _crouch.IsPressed();

        public void Lock()   => _lockCount++;
        public void Unlock() => _lockCount = Mathf.Max(0, _lockCount - 1);

        protected override void OnInit()
        {
            var asset = InputSystem.actions;
            if (asset == null)
            {
                Log.Error("未配置 project-wide Input Actions，输入模块不可用", LogChannel.Core);
                return;
            }

            _move   = asset.FindAction(MoveAction,   throwIfNotFound: false);
            _jump   = asset.FindAction(JumpAction,   throwIfNotFound: false);
            _attack = asset.FindAction(AttackAction, throwIfNotFound: false);
            _sprint = asset.FindAction(SprintAction, throwIfNotFound: false);
            _crouch = asset.FindAction(CrouchAction, throwIfNotFound: false);
            if (_move == null || _jump == null || _attack == null || _sprint == null || _crouch == null)
            {
                Log.Error($"Input Actions 缺少动作 {MoveAction}/{JumpAction}/{AttackAction}/{SprintAction}/{CrouchAction}", LogChannel.Core);
                return;
            }

            _move.Enable();
            _jump.Enable();
            _attack.Enable();
            _sprint.Enable();
            _crouch.Enable();
        }

        protected override void OnRelease()
        {
            _move?.Disable();
            _jump?.Disable();
            _attack?.Disable();
            _sprint?.Disable();
            _crouch?.Disable();
        }
    }
}

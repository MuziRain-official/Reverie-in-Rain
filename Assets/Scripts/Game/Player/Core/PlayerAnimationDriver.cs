using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 玩家动画驱动：按 控制层 > 行为层 > 基础运动层 的优先级选择全身动画。
    /// 各层只提交本层动画名与倍率，由本类在 Tick 时决定最终播放的 Animator 状态。
    /// </summary>
    public class PlayerAnimationDriver
    {
        private readonly Animator _animator;

        private string _baseName;
        private float _baseSpeed = 1f;
        private int _baseVersion;

        private string _actionName;
        private float _actionSpeed = 1f;
        private int _actionVersion;

        private string _controlName;
        private int _controlVersion;

        private string _appliedName;
        private int _appliedVersion;
        private float _appliedSpeed = -1f;

        public PlayerAnimationDriver(Animator animator)
        {
            _animator = animator;
        }

        /// <summary>提交基础运动层动画。</summary>
        public void SetBase(string name, float speed = 1f, bool restart = false)
        {
            if (string.IsNullOrEmpty(name)) return;

            bool changed = _baseName != name || !Mathf.Approximately(_baseSpeed, speed);
            _baseName = name;
            _baseSpeed = speed;
            if (changed || restart) _baseVersion++;
        }

        /// <summary>提交行为层动画。</summary>
        public void SetAction(string name, float speed = 1f, bool restart = false)
        {
            if (string.IsNullOrEmpty(name)) return;

            bool changed = _actionName != name || !Mathf.Approximately(_actionSpeed, speed);
            _actionName = name;
            _actionSpeed = speed;
            if (changed || restart) _actionVersion++;
        }

        /// <summary>清除行为层动画，恢复显示基础运动层动画。</summary>
        public void ClearAction()
        {
            _actionName = null;
            _actionSpeed = 1f;
            _actionVersion++;
        }

        /// <summary>提交控制层动画，优先级高于行为层与基础层。</summary>
        public void SetControl(string name)
        {
            if (string.IsNullOrEmpty(name)) return;
            if (_controlName == name) return;

            _controlName = name;
            _controlVersion++;
        }

        /// <summary>清除控制层动画。</summary>
        public void ClearControl()
        {
            if (_controlName == null) return;
            _controlName = null;
            _controlVersion++;
        }

        /// <summary>每帧根据优先级选层，并把需要切换或重播的动画提交给 Animator。</summary>
        public void Tick()
        {
            string name;
            float speed;
            int version;

            if (_controlName != null)
            {
                name = _controlName;
                speed = 1f;
                version = _controlVersion;
            }
            else if (_actionName != null)
            {
                name = _actionName;
                speed = _actionSpeed;
                version = _actionVersion;
            }
            else
            {
                name = _baseName;
                speed = _baseSpeed;
                version = _baseVersion;
            }

            if (name == null) return;

            if (name != _appliedName || version != _appliedVersion)
            {
                _animator.Play(name, 0, 0f);
                _appliedName = name;
                _appliedVersion = version;
            }

            if (!Mathf.Approximately(_appliedSpeed, speed))
            {
                _animator.speed = speed;
                _appliedSpeed = speed;
            }
        }
    }
}

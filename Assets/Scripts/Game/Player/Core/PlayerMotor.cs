using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 玩家运动执行器：汇总主动速度、垂直速度与外力速度，并统一写入 Rigidbody2D。
    /// 重力按配置施加到垂直通道；各状态只维护驱动量和外力，不直接拼接 Rigidbody 速度。
    /// </summary>
    public class PlayerMotor
    {
        private readonly PlayerContext _ctx;

        private float _horizontalVelocity;
        private float _verticalVelocity;
        private Vector2 _externalVelocity;

        public bool GravityEnabled { get; set; } = true;

        public float HorizontalVelocity => _horizontalVelocity;
        public float VerticalVelocity => _verticalVelocity;
        public Vector2 ExternalVelocity => _externalVelocity;

        public PlayerMotor(PlayerContext ctx)
        {
            _ctx = ctx;
        }

        /// <summary>设置主动水平速度。</summary>
        public void SetHorizontal(float velocity)
        {
            _horizontalVelocity = velocity;
        }

        /// <summary>设置主动垂直速度。</summary>
        public void SetVertical(float velocity)
        {
            _verticalVelocity = velocity;
        }

        /// <summary>设置外力速度（受击击退等），与主动速度叠加。</summary>
        public void SetExternalVelocity(Vector2 velocity)
        {
            _externalVelocity = velocity;
        }

        /// <summary>清除外力速度。</summary>
        public void ClearExternalVelocity()
        {
            _externalVelocity = Vector2.zero;
        }

        /// <summary>每个模拟步执行一次：施加重力并提交最终速度到 Rigidbody2D。</summary>
        public void Tick(float dt)
        {
            if (GravityEnabled)
            {
                var physics = _ctx.Config.Physics;
                _verticalVelocity += physics.Gravity * dt;
                if (_verticalVelocity < physics.MaxFallSpeed)
                    _verticalVelocity = physics.MaxFallSpeed;
            }

            var velocity = new Vector2(_horizontalVelocity, _verticalVelocity) + _externalVelocity;
            _ctx.Rb.linearVelocity = velocity;
        }
    }
}

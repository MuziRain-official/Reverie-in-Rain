using UnityEngine;

namespace Reverie.Game
{
    /// <summary>控制层请求类型，数值越小优先级越高。</summary>
    public enum PlayerRequestType
    {
        Death = 0,
        Hurt = 1,
        Stun = 2,
    }

    /// <summary>一条控制层请求，携带击退速度或持续时间。</summary>
    public struct PlayerRequest
    {
        public PlayerRequestType Type;
        public Vector2 Velocity;
        public float Duration;
    }

    /// <summary>
    /// 玩家请求仲裁器：同一轮只提交优先级最高的一条请求给控制层执行。
    /// 当前用于处理外部造成的死亡、受击与眩晕请求。
    /// </summary>
    public class PlayerRequestArbiter
    {
        private readonly PlayerContext _ctx;
        private bool _hasPending;
        private PlayerRequest _pending;

        public PlayerRequestArbiter(PlayerContext ctx)
        {
            _ctx = ctx;
        }

        /// <summary>提交一条请求；更高优先级的请求会覆盖同帧已有的低优先级请求。</summary>
        public void Submit(PlayerRequestType type, Vector2 velocity = default, float duration = 0f)
        {
            var request = new PlayerRequest { Type = type, Velocity = velocity, Duration = duration };
            if (!_hasPending || type < _pending.Type)
            {
                _pending = request;
                _hasPending = true;
            }
        }

        /// <summary>在模拟步开始时结算待处理请求。</summary>
        public void Process()
        {
            if (!_hasPending) return;

            var request = _pending;
            _pending = default;
            _hasPending = false;
            _ctx.Control.ApplyRequest(request);
        }
    }
}

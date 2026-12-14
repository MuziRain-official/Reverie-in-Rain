using Reverie.Framework;
using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 玩家入口组件：创建上下文与三域状态机，按固定顺序驱动采样、仲裁、控制、运动、行为与动画。
    /// 同时接收外部控制请求（受击、受控、死亡）并提供碰撞落地信息。
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private Animator anim;
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private PlayerConfig config;

        private PlayerContext _ctx;

        void Awake()
        {
            ConfigureRigidbody();
            config = ResolveConfig();
            _ctx = BuildContext(config);
        }

        void Start()
        {
            _ctx.Control.Start(ControlStateId.Normal);
            _ctx.Input.Enabled = _ctx.Control.InputEnabled;
            _ctx.Input.Sample();
            _ctx.Locomotion.Start(LocomotionStateId.Grounded);
            _ctx.Action.Start(ActionStateId.None);
        }

        void Update()
        {
            float dt = Time.deltaTime;

            _ctx.Control.Update();
            _ctx.Control.TickInvincibility(dt);
            _ctx.Arbiter.Process();

            _ctx.Input.Enabled = _ctx.Control.InputEnabled;
            _ctx.Input.Sample();

            _ctx.Locomotion.Update();
            _ctx.Action.Update();

            _ctx.Motor.Tick(dt);
            _ctx.Animation.Tick();
        }

        // —— 外部控制接口 ——

        /// <summary>提交受击请求：进入受击状态并携带击退速度。</summary>
        public void TakeHit(Vector2 knockback)
        {
            _ctx?.Arbiter.Submit(PlayerRequestType.Hurt, knockback);
        }

        /// <summary>提交受控请求：进入坐火休息、开宝箱、过场动画等外部控制状态。</summary>
        public void EnterBusy()
        {
            _ctx?.Arbiter.Submit(PlayerRequestType.Busy);
        }

        /// <summary>结束受控状态并恢复正常操作。</summary>
        public void ExitBusy()
        {
            _ctx?.Control.ExitBusy();
        }

        /// <summary>提交死亡请求。</summary>
        public void Kill()
        {
            _ctx?.Arbiter.Submit(PlayerRequestType.Death);
        }

        // —— 落地接触判断：碰撞体与脚下表面接触即视为在地面 ——

        void OnCollisionEnter2D(Collision2D collision) { SetGrounded(collision); }
        void OnCollisionStay2D(Collision2D collision) { SetGrounded(collision); }

        void OnCollisionExit2D(Collision2D collision)
        {
            if (_ctx != null)
                _ctx.Grounded = false;
        }

        void SetGrounded(Collision2D collision)
        {
            if (_ctx == null) return;

            foreach (var contact in collision.contacts)
            {
                if (contact.normal.y > 0.3f)
                {
                    _ctx.Grounded = true;
                    return;
                }
            }
        }

        private void ConfigureRigidbody()
        {
            if (rb == null) return;

            // 垂直运动由状态与 PlayerMotor 控制；碰撞体只负责落地接触。
            // 离散检测避免 CCD 忽略单向平台，最大下落速度下每步位移小于平台厚度。
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Discrete;
        }

        private PlayerConfig ResolveConfig()
        {
            if (config != null) return config;

            config = Resources.Load<PlayerConfig>("Configs/PlayerConfig");
            if (config != null) return config;

            Debug.LogError("缺少 PlayerConfig（Inspector 未引用且 Resources 无默认资产），使用代码默认值兜底。");
            return ScriptableObject.CreateInstance<PlayerConfig>();
        }

        private PlayerContext BuildContext(PlayerConfig resolvedConfig)
        {
            var ctx = new PlayerContext
            {
                Transform = transform,
                Rb = rb,
                Anim = anim,
                Config = resolvedConfig,
            };

            ctx.InputBuffer = new InputBuffer();
            ctx.Input = new PlayerInput(InputReader.Instance, ctx.InputBuffer);
            ctx.Motor = new PlayerMotor(ctx);
            ctx.Animation = new PlayerAnimationDriver(anim);
            ctx.Arbiter = new PlayerRequestArbiter(ctx);
            ctx.AttackRunner = new AttackRunner(ctx);
            ctx.Locomotion = new LocomotionStateMachine(ctx);
            ctx.Action = new ActionStateMachine(ctx);
            ctx.Control = new ControlStateMachine(ctx);

            return ctx;
        }
    }
}

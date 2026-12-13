using Reverie.Framework;
using UnityEngine;

namespace Reverie.Game
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private Animator    anim;
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private PlayerMovementConfig move; // 手感参数：Inspector 上直接展开调（移速/跳跃/冲刺/滑铲/重力…）

        private PlayerStateMachine _fsm;
        private PlayerContext      _ctx;

        void Awake()
        {
            // 不做重力：移动/跳跃速度全由状态机代码控制；碰撞体只负责落地接触判断
            // 注意：不能开 Continuous——CCD 会无视单向平台（PlatformEffector2D）直接穿过；
            // 下落最快 -18，Discrete 每步 0.36m < 平台厚度 1，不会穿透
            if (rb != null)
            {
                rb.gravityScale   = 0f;
                rb.freezeRotation = true;
                rb.collisionDetectionMode = CollisionDetectionMode2D.Discrete;
            }

            // 手感参数：优先用 Inspector 上挂的资产；没挂则回退 Resources 默认资产，再缺用代码默认值兜底
            if (move == null)
                move = Resources.Load<PlayerMovementConfig>("Configs/PlayerMovement");
            if (move == null)
            {
                Debug.LogError("缺少 PlayerMovementConfig（Inspector 未挂且 Resources 无默认资产），用代码默认值兜底");
                move = ScriptableObject.CreateInstance<PlayerMovementConfig>();
            }

            _ctx = new PlayerContext
            {
                Transform = transform,
                Rb        = rb,
                Anim      = anim,
                Input     = InputReader.Instance,
                Move      = move,
            };

            _fsm = new PlayerStateMachine(_ctx);
        }

        void Start()
        {
            _fsm.Start(PlayerStateId.Ground);
        }

        void Update()
        {
            _fsm.Update();
        }

        // —— 落地接触判断：碰撞体与「脚下表面」（接触法线朝上）接触即视为在地面 ——
        void OnCollisionEnter2D(Collision2D collision) { SetGrounded(collision); }
        void OnCollisionStay2D(Collision2D collision)  { SetGrounded(collision); }
        void OnCollisionExit2D(Collision2D collision)  { _ctx.Grounded = false; } // 分离即清空；若仍踩着其它面，Stay 会立刻置回

        void SetGrounded(Collision2D collision)
        {
            foreach (var contact in collision.contacts)
            {
                if (contact.normal.y > 0.3f) { _ctx.Grounded = true; return; }
            }
        }
    }
}

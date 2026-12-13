using Reverie.Framework;
using UnityEngine;

namespace Reverie.Game
{
    // 跳跃入口：ChangeState(Air) 前由前导状态写入，AirState.OnEnter 消费后复位。
    // Ground=普通跳（站立/奔跑起跳）；Sprint=冲刺跳（疾跑起跳）；Fall=踩空坠落（不播起跳）。
    public enum JumpEntry { Ground, Sprint, Fall }

    // 落地类型：AirState 落地前写入，LandState.OnEnter 消费。
    public enum LandKind { Land, HeavyLand, DashLand }

    public class PlayerContext
    {
        public Transform   Transform;
        public Rigidbody2D Rb;
        public Animator    Anim;
        public InputReader Input;

        // 朝向：1=右，-1=左。
        public int Facing = 1;

        // 攻击入口：ChangeState(Attack) 前由前导状态写入，AttackState.OnEnter 消费后复位为 Ground。
        public AttackEntry AttackEntry = AttackEntry.Ground;

        // 跳跃入口 / 落地类型：同「入口 + 消费复位」模式。
        public JumpEntry JumpEntry = JumpEntry.Ground;
        public LandKind  LandKind  = LandKind.Land;

        // 移动手感参数：SO 在 Inspector 可调（Assets/Resources/Configs/PlayerMovement.asset）
        public PlayerMovementConfig Move;

        // 是否在地面：PlayerController 的碰撞回调维护（脚部碰撞体与「脚下表面」接触即 true）
        public bool Grounded;
    }
}

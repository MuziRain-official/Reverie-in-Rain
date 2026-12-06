using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 攻击输入类型。第一版只有 Light；Heavy / Skill 先占位，等做重击和技能时接 InputReader。
    /// </summary>
    public enum AttackInput
    {
        Light,
        // Heavy,
        // Skill,
    }

    /// <summary>
    /// 一招的攻击数据。
    ///
    /// 真正的战斗从这一招能派生到哪一招，由 transitions 决定；
    /// 轻1 / 轻2 / 重斩 / 上挑 都是这个类型的不同实例，不各写一个状态类。
    /// </summary>
    [CreateAssetMenu(menuName = "Reverie/Combat/Attack Definition", fileName = "Attack_")]
    public class AttackDefinition : ScriptableObject
    {
        [Header("表现")]
        public string stateName;          // 动画状态名（= Player.controller 里的 state），不是 clip 名

        [Header("手感")]
        public float duration = 0.5f;     // 片段时长（秒）。必须手填，不能运行时读 Animator：
                                          // Animator.Play() 只是请求切换，当前状态信息下一帧才更新，
                                          // 刚 Play 完就读 length 拿到的是上一个状态的时长。
        public float cancelTime;          // 过了这一刻才允许派生下一招（秒）
        public float inputBuffer = 0.15f; // 输入缓冲：提前按下的攻击键保留多久（秒）

        [Header("留空：命中判定，当前不读取")]
        public AttackHitboxData[] hitboxes;

        [Header("留空：派生条件，当前不读取")]
        public bool requireHit;

        [Header("留空：位移，当前不读取")]
        public bool    canMove;
        public Vector2 moveVelocity;

        [Header("派生")]
        public AttackTransition[] transitions;
    }

    /// <summary>一次攻击判定框。当前只作为数据占位，AttackRunner 不读。</summary>
    [System.Serializable]
    public class AttackHitboxData
    {
        public float   startTime;
        public float   endTime;
        public Vector2 offset;
        public Vector2 size;
        public int     damage;
        public float   knockback;
    }

    /// <summary>一条派生关系：在该招的 cancelTime 之后，按 input 可以切到 nextAttack。</summary>
    [System.Serializable]
    public class AttackTransition
    {
        public AttackInput      input;
        public AttackDefinition nextAttack;
    }
}

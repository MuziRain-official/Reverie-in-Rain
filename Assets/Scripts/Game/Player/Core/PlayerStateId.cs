namespace Reverie.Game
{
    /// <summary>
    /// 玩家状态标识：FsmBase 字典的 key。
    ///
    /// 按「控制模式」划分，不按动画划分：一个状态可以播多段动画
    /// （例如 Ground 内部按摇杆幅度切 待机/行走/奔跑/疾跑）。
    ///
    /// v1 实现 Ground / Dash / Slide / Attack / Crouch / Air / Land，其余先占位：
    /// 枚举里一次性开满，后续实现某个状态时在 PlayerStateMachine 补一行 Register 即可，
    /// 不动枚举结构。
    /// </summary>
    public enum PlayerStateId
    {
        // ===== v1 实现 =====
        Ground,   // 地面：站立 / 行走 / 奔跑 / 疾跑（合一）
        Dash,     // 冲刺：按 Shift（静止和移动中都进；移动中结束后按住 Shift 续疾跑）
        Slide,    // 滑铲：移动/疾跑中按住 Ctrl，或下蹲中给位移输入
        Attack,   // 攻击 / 技能（单状态，招式由 AttackDefinition 决定）
        Crouch,   // 下蹲：站立时按住 Ctrl；松开回 Ground
        Air,      // 空中：起跳 → 顶点过渡 → 下落（普通跳 / 冲刺跳一套）
        Land,     // 落地：普通 / 重 / 冲刺（锁输入，减速位移，播完回 Ground）
        // ===== 占位（后续实现，位置已留）=====
        Roll,      // 翻滚
        WallSlide, // 贴墙滑落
        WallJump,  // 蹬墙跳
        EdgeGrab,  // 抓边缘
        Ladder,    // 爬梯（上/下）
        Hurt,      // 受击
        Knockback, // 击退
        Dead,      // 死亡
        Rest,      // 休息（长椅）
    }
}

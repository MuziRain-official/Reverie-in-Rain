namespace Reverie.Game
{
    /// <summary>
    /// 动画状态名：与 Animator controller 里的 state 名一致。
    /// Animator.Play 按 state 名查找，写错是静默失败（只打一条 Error 日志），所以统一放这里。
    ///
    /// ⚠️ 与角色当前挂的 Player.controller state 名一致：
    /// 待机/起跑/奔跑/奔跑停步/疾跑/疾跑停步/冲刺/冲刺轻击/下蹲攻击 + 行走/滑铲/下蹲三件套 +
    /// 起跳/跳跃下落/下落/落地/重落地/冲刺跳跃/冲刺下落/冲刺落地（用户新加）+ Light_1~4。
    /// 其余常量（疾跑起步/冲刺循环/滑铲循环等）来自「完整」controller，等接入后才会播。
    /// </summary>
    public static class PlayerAnim
    {
        // —— 地面移动 ——
        public const string Idle        = "乔安娜_待机";
        public const string Run         = "乔安娜_奔跑";
        public const string Sprint      = "乔安娜_疾跑";
        public const string SprintStart = "乔安娜_疾跑起步"; // 完整 controller 才有，暂不引用
        public const string RunStart    = "乔安娜_起跑";     // 起跑加速过渡，一次性
        public const string RunStop     = "乔安娜_奔跑停步"; // 奔跑结束减速，一次性
        public const string SprintStop  = "乔安娜_疾跑停步"; // 疾跑结束减速，一次性

        // —— 跳跃：普通一套 ——
        public const string Jump      = "乔安娜_起跳";     // 起跳上升，一次性
        public const string JumpFall  = "乔安娜_跳跃下落"; // 顶点过渡，一次性
        public const string Fall      = "乔安娜_下落";     // 下落，循环
        public const string Land      = "乔安娜_落地";     // 普通落地，一次性
        public const string HeavyLand = "乔安娜_重落地";   // 重落地，一次性

        // —— 跳跃：冲刺一套（疾跑起跳）——
        public const string DashJump = "乔安娜_冲刺跳跃"; // 冲刺起跳，一次性
        public const string DashFall = "乔安娜_冲刺下落"; // 冲刺下落，循环
        public const string DashLand = "乔安娜_冲刺落地"; // 冲刺落地，一次性

        // —— 冲刺 / 滑铲 ——
        public const string Dash      = "乔安娜_冲刺";
        public const string DashLoop  = "乔安娜_冲刺循环";
        public const string Slide     = "乔安娜_滑铲";
        public const string SlideLoop = "乔安娜_滑铲循环";

        // —— 下蹲（三段式：压入 → 保持循环 → 起身）——
        public const string Crouch     = "乔安娜_下蹲";     // 进入，一次性
        public const string CrouchHold = "乔安娜_保持蹲姿"; // 按住 Ctrl 时循环
        public const string CrouchUp   = "乔安娜_起身";     // 松开 Ctrl 起身，一次性
    }
}

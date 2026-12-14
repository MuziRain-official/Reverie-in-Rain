namespace Reverie.Game
{
    /// <summary>
    /// 玩家动画状态名：与 Animator controller 中的 state 名一致。
    /// Animator.Play 按状态名查找，名称错误只会输出错误日志，因此集中定义在此。
    /// </summary>
    public static class PlayerAnim
    {
        // 地面移动
        public const string Idle = "乔安娜_待机";
        public const string Run = "乔安娜_奔跑";
        public const string Sprint = "乔安娜_疾跑";
        public const string RunStart = "乔安娜_起跑";
        public const string RunStop = "乔安娜_奔跑停步";
        public const string SprintStop = "乔安娜_疾跑停步";

        // 普通跳跃
        public const string Jump = "乔安娜_起跳";
        public const string JumpFall = "乔安娜_跳跃下落";
        public const string Fall = "乔安娜_下落";
        public const string Land = "乔安娜_落地";
        public const string HeavyLand = "乔安娜_重落地";

        // 冲刺跳跃
        public const string DashJump = "乔安娜_冲刺跳跃";
        public const string DashFall = "乔安娜_冲刺下落";
        public const string DashLand = "乔安娜_冲刺落地";

        // 冲刺 / 滑铲
        public const string Dash = "乔安娜_冲刺";
        public const string Slide = "乔安娜_滑铲";

        // 下蹲三段式
        public const string Crouch = "乔安娜_下蹲";
        public const string CrouchHold = "乔安娜_保持蹲姿";
        public const string CrouchUp = "乔安娜_起身";
    }
}

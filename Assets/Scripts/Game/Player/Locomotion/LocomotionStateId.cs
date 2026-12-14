namespace Reverie.Game
{
    /// <summary>运动层状态标识，每个状态内部再维护具体子阶段。</summary>
    public enum LocomotionStateId
    {
        Grounded,
        Airborne,
        Climb,
    }

    /// <summary>进入空中状态时的起跳来源。</summary>
    public enum JumpEntry
    {
        Ground,
        Sprint,
        Fall,
    }

    /// <summary>落地类型，决定落地阶段使用的动画与时长。</summary>
    public enum LandKind
    {
        Land,
        HeavyLand,
        DashLand,
    }
}

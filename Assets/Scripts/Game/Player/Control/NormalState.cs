namespace Reverie.Game
{
    /// <summary>正常控制状态：允许玩家输入并按常规流程推进运动与行为。</summary>
    public class NormalState : ControlStateBase
    {
        public NormalState(ControlStateMachine machine) : base(machine) { }
    }
}

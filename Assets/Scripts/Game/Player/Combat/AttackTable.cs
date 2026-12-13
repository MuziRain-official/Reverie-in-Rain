namespace Reverie.Game
{
    /// <summary>
    /// 运行时招式入口。资源放在 Assets/Resources/Combat/Attacks/，
    /// 文件名与招式名一致，例如 Light_1.asset。
    /// </summary>
    public static class AttackTable
    {
        public static AttackDefinition Light1 => Load("Light_1");
        public static AttackDefinition Light2 => Load("Light_2");
        public static AttackDefinition Light3 => Load("Light_3");
        public static AttackDefinition Light4 => Load("Light_4");

        /// <summary>下蹲攻击：独立入口，不参与地面连段。</summary>
        public static AttackDefinition Crouch1 => Load("Crouch_1");

        /// <summary>冲刺攻击：疾跑/冲刺中按攻击的入口，单式无派生。</summary>
        public static AttackDefinition Sprint1 => Load("Sprint_1");

        /// <summary>按入口取第一招。以后空中攻击加枚举值即可。</summary>
        public static AttackDefinition EntryFor(AttackEntry entry)
        {
            switch (entry)
            {
                case AttackEntry.Crouch: return Crouch1;
                case AttackEntry.Sprint: return Sprint1;
                default:                 return Light1;
            }
        }

        private static AttackDefinition Load(string name)
        {
            var definition = UnityEngine.Resources.Load<AttackDefinition>("Combat/Attacks/" + name);
            if (definition == null)
                UnityEngine.Debug.LogError($"找不到招式资源：Resources/Combat/Attacks/{name}.asset");
            return definition;
        }
    }
}

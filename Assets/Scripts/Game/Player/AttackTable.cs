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

        private static AttackDefinition Load(string name)
        {
            var definition = UnityEngine.Resources.Load<AttackDefinition>("Combat/Attacks/" + name);
            if (definition == null)
                UnityEngine.Debug.LogError($"找不到招式资源：Resources/Combat/Attacks/{name}.asset");
            return definition;
        }
    }
}

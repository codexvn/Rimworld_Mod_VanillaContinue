using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaContinue
{
    /// <summary>
    /// 逆重飞船剧本的开局代码会把初始飞船上所有带燃料组件的建筑加满，原意是装满化合燃料箱。
    /// 新游戏生成阶段跳过对逆重引擎的加注，引擎的玻璃钢只能由玩家投入。
    /// </summary>
    [HarmonyPatch(typeof(CompRefuelable), nameof(CompRefuelable.Refuel), new[] { typeof(float) })]
    public static class Patch_CompRefuelable_ScenarioStart
    {
        static bool Prefix(CompRefuelable __instance)
        {
            return Find.GameInitData == null || __instance.parent.def != ThingDefOf.GravEngine;
        }
    }
}

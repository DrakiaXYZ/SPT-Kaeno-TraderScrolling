using System.Reflection;
using SPTushonka.Reflection.Patching;
using EFT.UI;
using HarmonyLib;
using Comfort.Common;

namespace TraderScrolling
{
    public class TraderScrollingPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(TraderScreensGroup), nameof(TraderScreensGroup.Show));
        }

        [PatchPostfix]
        public static void PatchPostFix()
        {
            // IL2CPP: custom MonoBehaviours need class injection, so the old "AddComponent<Script>()"
            // (which only ran Awake once) is now a direct, idempotent call.
            TraderScrollingScript.Apply();
        }
    }
}

using SPTushonka.Reflection.Patching;
using EFT.UI;
using System.Reflection;

namespace TraderScrolling
{
    public class PlayerCardPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(DisplayMoneyPanelTMPText).GetMethod("Show", BindingFlags.Public | BindingFlags.Instance);
        }

        [PatchPostfix]
        public static void PatchPostFix()
        {
            PlayerCardScript.Apply();
        }
    }
}

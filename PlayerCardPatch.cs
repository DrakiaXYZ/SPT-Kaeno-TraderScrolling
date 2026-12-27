using SPTushonka.Reflection.Patching;
using EFT.UI;
using HarmonyLib;
using System.Reflection;

namespace TraderScrolling
{
    public class PlayerCardPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(DisplayMoneyPanelTMPText), nameof(DisplayMoneyPanelTMPText.Show));
        }

        [PatchPostfix]
        public static void PatchPostFix()
        {
            var gameObject = MenuUI.Instance.gameObject;
            var check = gameObject.GetComponentInChildren<PlayerCardScript>();

            if (check != null)
            {
                return;
            }

            gameObject.AddComponent<PlayerCardScript>();
        }
    }
}

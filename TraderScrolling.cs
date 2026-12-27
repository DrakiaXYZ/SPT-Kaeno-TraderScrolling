using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using SPTushonka.Reflection.Patching;

namespace TraderScrolling
{
    [BepInPlugin("com.kaeno.TraderScrolling", "Kaeno-TraderScrolling", "4.2.0")]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    public class TraderScrolling : BasePlugin
    {
        internal static ConfigEntry<float> ScrollWheelSpeed { get; set; }
        
        
        public override void Load()
        {
            InitConfiguration();
            new TraderScrollingPatch().Enable();
            new PlayerCardPatch().Enable();

            ModulePatch.Summarise("TraderScrolling");
        }

        private void InitConfiguration()
        {
            ScrollWheelSpeed = Config.Bind("Config", "Scroll Wheel Speed", 30f, "Adjusts scrolling speed when using mousewheel");
        }
    }
}

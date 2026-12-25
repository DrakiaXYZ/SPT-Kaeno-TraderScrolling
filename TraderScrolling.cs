using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;

namespace TraderScrolling
{
    [BepInPlugin("com.kaeno.TraderScrolling", "Kaeno-TraderScrolling", "5.0.0")]
    [BepInDependency("com.sptushonka.core")]
    public class TraderScrolling : BasePlugin
    {
        internal static ManualLogSource LogSource;
        internal static ConfigEntry<float> ScrollWheelSpeed { get; set; }

        public override void Load()
        {
            LogSource = Log;
            InitConfiguration();

            // Plain .NET event on a BepInEx config entry, so += is fine under IL2CPP.
            ScrollWheelSpeed.SettingChanged += (a, b) => TraderScrollingScript.AdjustScrollSpeed();

            new TraderScrollingPatch().Enable();
            new PlayerCardPatch().Enable();
        }

        private void InitConfiguration()
        {
            ScrollWheelSpeed = Config.Bind("Config", "Scroll Wheel Speed", 30f, "Adjusts scrolling speed when using mousewheel");
        }
    }
}

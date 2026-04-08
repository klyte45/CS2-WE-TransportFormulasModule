using Belzont.Interfaces;
using Game.Modding;
using Game.Settings;
using Unity.Entities;

namespace WE_TFM
{
    [SettingsUIShowGroupName(kTroubleshootingSection)]
    public class WE_TFMData(IMod mod) : BasicModData(mod)
    {
        public const string kGeneralTab = "General";
        public const string kTroubleshootingSection = "Troubleshooting";

        private readonly WE_TFMMod mod = mod as WE_TFMMod;

        public override void OnSetDefaults()
        {
        }

        [SettingsUISection(kGeneralTab, kTroubleshootingSection)]
        [SettingsUIButton]
        public bool ResetConnections
        {
            set
            {
                World.DefaultGameObjectInjectionWorld.GetOrCreateSystemManaged<WE_TFM_PlatformMappingSystem>().MarkToResetWaypointsDestinations();
            }
        }

        [SettingsUISection(kGeneralTab, kTroubleshootingSection)]
        [SettingsUIButton]
        public bool ResetPlatformPlacingCache
        {
            set
            {
                World.DefaultGameObjectInjectionWorld.GetOrCreateSystemManaged<WE_TFM_PlatformMappingSystem>().MarkToResetPlatformPlacingCache();
            }
        }
    }
}


using UnityEditor;

namespace PlayTradeX.Editor
{
    public static class PlayTradeXSettingsMenu
    {
        [MenuItem("PlayTradeX/Open Settings", false, 20)]
        public static void OpenSettings()
        {
            SettingsService.OpenProjectSettings(
                "Project/PlayTradeX"
            );
        }
    }
}

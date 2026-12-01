#if UNITY_2019_4_OR_NEWER
using UnityEditor;

namespace com.mrsquirrely.honeyliquid.Editor
{
    static class LiquidEditorMenu
    {

        [MenuItem(HoneyLiquidPackage.RootMenu + "Info", false, 0)]
        public static void OpenSettings()
        {
            var windowTitle = LiquidSettingsWindow.WindowTitle;
            LiquidSettingsWindow.ShowTowardsInspector(windowTitle.text, windowTitle.image);
        }
    }
}
#endif

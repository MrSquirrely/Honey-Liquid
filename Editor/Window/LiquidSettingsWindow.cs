#if UNITY_2019_4_OR_NEWER
using UnityEngine;
using UnityEngine.UIElements;

namespace com.mrsquirrely.honeyliquid.Editor
{
    class LiquidSettingsWindow : PackageSettingsWindow<LiquidSettingsWindow>
    {
	    internal override IPackageInfo GetPackageInfo()
#if HONEY_LIQUID_PLUGIN
		    => new PluginInfo();
#else
            => new HoneyLiquidPackageInfo(HoneyLiquidPackage.PackageName);
#endif

        protected override void OnWindowEnable(VisualElement root)
        {
            //AddTab("Settings", new SettingsTab());
            AddTab("Info", new AboutTab());
        }

        public static GUIContent WindowTitle => new GUIContent(HoneyLiquidPackage.DisplayName);
    }
}
#endif
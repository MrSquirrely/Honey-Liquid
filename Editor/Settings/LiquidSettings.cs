using com.mrsquirrely.honeyliquid.Plugins;

namespace com.mrsquirrely.honeyliquid.Editor
{
    /// <summary>
    /// Scene Management Settings scriptable object.
    /// You can modify this settings using C# or Scene Management Editor Window.
    /// </summary>
    class LiquidSettings : PackageScriptableSettingsSingleton<LiquidSettings>
    {
        protected override bool IsEditorOnly => true;
        public override string PackageName => HoneyLiquidPackage.PackageName;
    }
}

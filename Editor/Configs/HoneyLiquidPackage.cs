namespace com.mrsquirrely.honeyliquid.Editor
{
	static class HoneyLiquidPackage
	{
		public const string ZibraAiSupportEmail = "support@zibraai.com";
		public const string ZibraAiCeoEMail = "ceo@zibraai.com";
		public const string ZibraAiWebsiteRootUrl = "https://zibra.ai/";
		public const string ZibraAiLinkedinUrl = "https://www.linkedin.com/company/zibra-ai/";
		public const string ZibraAiFBUrl = "https://www.facebook.com/zibraAI/";
		public const string ZibraAiYoutubeUrl = "https://www.youtube.com/channel/UC2AkLxzSIFTB1E2lvNs73xg";
		public const string ZibraAiDiscordUrl = "https://discord.gg/G4FNajB3D9";
		public const string RepositoryUrl = "https://github.com/MrSquirrely/Honey-Liquid";

		public const string PackageName = "com.mrsquirrely.honey-liquid";
		public const string DisplayName = "Honey Liquid";
		public const string RootMenu = DisplayName + "/";

#if HONEY_LIQUID_PLUGIN
        public static readonly string RootPath = "Assets/Plugins/HoneyLiquid";
#else
		public static readonly string RootPath = PackageManagerUtility.GetPackageRootPath(PackageName);
#endif

		internal static readonly string WindowTabsPath = $"{RootPath}/Editor/Window/Tabs";

		internal static readonly string UIToolkitPath = $"{RootPath}/Editor/UIToolkit";
		internal static readonly string UIToolkitControlsPath = $"{UIToolkitPath}/Controls";

		public static readonly string EditorArtAssetsPath = $"{RootPath}/Editor/Art";
		public static readonly string EditorIconAssetsPath = $"{EditorArtAssetsPath}/Icons";
		public static readonly string EditorFontAssetsPath = $"{EditorArtAssetsPath}/Fonts";
	}
}

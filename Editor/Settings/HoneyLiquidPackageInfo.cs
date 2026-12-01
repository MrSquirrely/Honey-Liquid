#if !HONEY_LIQUID_PLUGIN
using UnityEditor.PackageManager;

namespace com.mrsquirrely.honeyliquid.Editor
{
	class HoneyLiquidPackageInfo : IPackageInfo
	{
		public string DisplayName => m_PackageInfo.displayName;
		public string Description => m_PackageInfo.description;
		public string Version => m_PackageInfo.version;

		PackageInfo m_PackageInfo;
		public HoneyLiquidPackageInfo(string packageName)
		{
			m_PackageInfo = PackageManagerUtility.GetPackageInfo(packageName);
		}
	}
}
#endif

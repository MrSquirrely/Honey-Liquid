#if UNITY_2019_4_OR_NEWER
using UnityEditor;
using UnityEngine.UIElements;

namespace com.mrsquirrely.honeyliquid.Editor
{
    class SettingsTab : BaseTab
    {
        readonly VisualElement m_StackVisualizersRoot;

        public SettingsTab()
            : base($"{HoneyLiquidPackage.WindowTabsPath}/SettingsTab")
        {
        }

        void ModeChanged (PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingPlayMode )
            {
                m_StackVisualizersRoot.Clear();
            }
        }
    }
}
#endif
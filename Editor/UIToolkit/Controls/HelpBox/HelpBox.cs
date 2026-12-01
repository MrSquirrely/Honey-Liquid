#if UNITY_2019_4_OR_NEWER
using UnityEditor;
using UnityEngine.UIElements;

namespace com.mrsquirrely.honeyliquid.Editor
{
    /// <summary>
    /// The HelpBox component is a UI Toolkit analog for
    /// <see href="https://docs.unity3d.com/ScriptReference/EditorGUILayout.HelpBox.html">EditorGUILayout.HelpBox</see>.
    /// </summary>
    [UxmlElement]
    partial class HelpBox : BindableElement
    {
        /// <summary>
        /// The message text.
        /// </summary>
        [UxmlAttribute("text")]
        public string Text { get; set; }
        
        /// <summary>
        /// The type of message.
        /// </summary>
        [UxmlAttribute("type")]
        public MessageType MessageType { get; set; }

        /// <summary>
        /// Creates HelpBox control.
        /// </summary>
        public HelpBox()
        {
            Add(new IMGUIContainer(() =>
            {
                EditorGUILayout.HelpBox(Text, MessageType, true);
            }));
        }
    }
}
#endif
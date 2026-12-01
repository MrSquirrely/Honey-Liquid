#if UNITY_2019_4_OR_NEWER
using UnityEngine;
using UnityEngine.UIElements;

namespace com.mrsquirrely.honeyliquid.Editor
{
    [UxmlElement]
    partial class Hyperlink : BindableElement
    {
        public const string USSClassName = "honey-liquid-hyperlink-block";
        public const string HeaderUssClassName = USSClassName + "__header";
        public const string ContentUssClassName = USSClassName + "__content";

        string m_Link;
        readonly VisualElement m_Container;

        public override VisualElement contentContainer => m_Container;

        [UxmlAttribute("link")]
        public string Link
        {
            get => m_Link;
            set => m_Link = value;
        }

        public Hyperlink()
        {
            AddToClassList(USSClassName);
            
            var button = new Button()
            {
                name = "header",
            };
            button.clicked += () => { Application.OpenURL(m_Link); };
            button.AddToClassList(HeaderUssClassName);
            
            m_Container = new VisualElement()
            {
                name = "content",
            };
            m_Container.AddToClassList(ContentUssClassName);
            
            button.Add(m_Container);
            
            hierarchy.Add(button);

            UIToolkitEditorUtility.ApplyStyleForInternalControl(this, nameof(Hyperlink));
        }
    }
}
#endif
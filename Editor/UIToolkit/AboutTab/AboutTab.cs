using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

#if UNITY_2019_4_OR_NEWER
namespace com.mrsquirrely.honeyliquid.Editor
{
    class AboutTab : BaseTab
    {
        public AboutTab()
            : base($"{HoneyLiquidPackage.UIToolkitPath}/AboutTab/AboutTab")

        {
            var supportMailHyperlink = this.Q<Hyperlink>("supportEmail");
            supportMailHyperlink.Link = "mailto:" + HoneyLiquidPackage.ZibraAiSupportEmail;
            
            var supportMailLabel = this.Q<Label>("supportEmailText");
            supportMailLabel.text = HoneyLiquidPackage.ZibraAiSupportEmail;
            
            var ceoMailHyperlink = this.Q<Hyperlink>("ceoEmail");
            ceoMailHyperlink.Link = "mailto:" + HoneyLiquidPackage.ZibraAiCeoEMail;
            
            var ceoMailLabel = this.Q<Label>("ceoEmailText");
            ceoMailLabel.text = HoneyLiquidPackage.ZibraAiCeoEMail;
            
            var linkedinHyperlink = this.Q<Hyperlink>("LinkedinElement");
            linkedinHyperlink.Link = HoneyLiquidPackage.ZibraAiLinkedinUrl;
            
            var fbHyperlink = this.Q<Hyperlink>("FacebookElement");
            fbHyperlink.Link = HoneyLiquidPackage.ZibraAiFBUrl;
            
            var youtubeHyperlink = this.Q<Hyperlink>("YoutubeElement");
            youtubeHyperlink.Link = HoneyLiquidPackage.ZibraAiYoutubeUrl;
            
            var discordHyperlink = this.Q<Hyperlink>("DicordElement");
            discordHyperlink.Link = HoneyLiquidPackage.ZibraAiDiscordUrl;
            
            var logoHyperlink = this.Q<Hyperlink>("LogoElement");
            logoHyperlink.Link = HoneyLiquidPackage.ZibraAiWebsiteRootUrl;
        }
    }
}
#endif
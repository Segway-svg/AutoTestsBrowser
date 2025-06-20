using OpenQA.Selenium;
using Task3.ConfigData;
using Task3.ConfigData.Utils;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class NestedFrameWrapper : BasePage
    {
        public NestedFrameWrapper() 
        { 
            Name = nameof(NestedFrameWrapper);
        }
        TextBlock FrameWrapperEl { get; set; } = new TextBlock(By.TagName("iframe"));
        private string FrameId { get; set; } = "frame1";
        private string ChildIframeAttribute { get; set; } = "srcdoc";

        public string GetChildIframeText()
        {
            NestedFrameUtils.EnterFrame(FrameId);

            var attr = FrameWrapperEl.GetAttribute(ChildIframeAttribute);

            NestedFrameUtils.ExitFrame();

            return attr;
        }

        public string GetParentFrameText()
        {
            NestedFrameUtils.EnterFrame(FrameId);

            var bodyText = DriverFactory.GetInstance()
                .FindElement(By.TagName("body"))
                .Text;

            NestedFrameUtils.ExitFrame();

            return bodyText;
        }
    }
}

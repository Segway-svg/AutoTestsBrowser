using OpenQA.Selenium;
using Task3.ConfigData;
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
            EnterFrame();

            var attr = FrameWrapperEl.GetAttribute(ChildIframeAttribute);

            ExitFrame();

            return attr;
        }

        public string GetParentFrameText()
        {
            EnterFrame();

            var bodyText = DriverFactory.GetInstance()
                .FindElement(By.TagName("body"))
                .Text;

            ExitFrame();

            return bodyText;
        }

        public void EnterFrame()
        {
            DriverFactory.GetInstance().SwitchTo().Frame(FrameId);

        }

        public void ExitFrame()
        {
            DriverFactory.GetInstance().SwitchTo().DefaultContent();
        }
    }
}

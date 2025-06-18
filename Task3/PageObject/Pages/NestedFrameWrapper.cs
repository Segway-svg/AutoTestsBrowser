using OpenQA.Selenium;
using Task3.ConfigData;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class NestedFrameWrapper : BasePage
    {
        FrameWrapperElement FrameWrapperEl { get; set; } = new FrameWrapperElement(By.TagName("iframe"));
        private string FrameId { get; set; } = "frame1";
        private string ChildIframeAttribute { get; set; } = "srcdoc";


        public string GetChildIframeText(int seconds)
        {
            EnterFrame();

            var el = FrameWrapperEl.FindElement(seconds);

            var text = el.GetAttribute(ChildIframeAttribute).ToString();

            ExitFrame();

            return text;
        }

        public string GetParentFrameText(int seconds)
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

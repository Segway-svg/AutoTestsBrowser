using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task3.ConfigData;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class FramesWrapper : BasePage
    {
        FrameWrapperElement FrameWrapperEl { get; set; } = new FrameWrapperElement(By.XPath("//*[@id='sampleHeading']"));
        private string BigFrameId { get; set; } = "frame1";
        private string SmallFrameId { get; set; } = "frame2";

        public string GetBigFrameTextPair(int seconds)
        {
            EnterFrame(BigFrameId);

            var text = FrameWrapperEl.FindElement(seconds).Text;

            ExitFrame();

            return text;
        }

        public string GetSmallFrameTextPair(int seconds)
        {
            EnterFrame(SmallFrameId);

            var text = FrameWrapperEl.FindElement(seconds).Text;

            ExitFrame();

            return text;
        }

        public void EnterFrame(string frameId)
        {
            DriverFactory.GetInstance().SwitchTo().Frame(frameId);

        }

        public void ExitFrame()
        {
            DriverFactory.GetInstance().SwitchTo().DefaultContent();
        }
    }
}

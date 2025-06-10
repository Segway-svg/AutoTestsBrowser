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
        private string bigFrameId { get; set; } = "frame1";
        private string smallFrameId { get; set; } = "frame2";

        public string GetBigFrameTextPair(int seconds)
        {
            EnterFrame(bigFrameId);

            var text = FrameWrapperEl.FindElement(seconds).Text;

            ExitFrame();

            return text;
        }

        public string GetSmallFrameTextPair(int seconds)
        {
            EnterFrame(smallFrameId);

            var text = FrameWrapperEl.FindElement(seconds).Text;

            ExitFrame();

            return text;
        }

        public void EnterFrame(string frameId)
        {
            DriverFactory.GetBrowser().SwitchTo().Frame(frameId);

        }

        public void ExitFrame()
        {
            DriverFactory.GetBrowser().SwitchTo().DefaultContent();
        }
    }
}

using OpenQA.Selenium;
using Task3.Elements.Buttons;
using Task3.PageObject.Pages;

namespace Task3.ConfigData
{
    public static class FrameUtils
    {
        static TextBlock FrameWrapperEl { get; set; } = new TextBlock(By.XPath("//*[@id='sampleHeading']"));
        private static string BigFrameId { get; set; } = "frame1";
        private static string SmallFrameId { get; set; } = "frame2";

        public static string GetBigFrameTextPair()
        {
            EnterFrame(BigFrameId);

            var text = FrameWrapperEl.GetText();

            ExitFrame();

            return text;
        }

        public static string GetSmallFrameTextPair()
        {
            EnterFrame(SmallFrameId);

            var text = FrameWrapperEl.GetText();

            ExitFrame();

            return text;
        }

        public static void EnterFrame(string frameId)
        {
            DriverFactory.GetInstance().SwitchTo().Frame(frameId);
        }

        public static void ExitFrame()
        {
            DriverFactory.GetInstance().SwitchTo().DefaultContent();
        }

        public static string GetFrameWrapperText()
        {
            var frame1Wrapper = new NestedFrameWrapper();

            return frame1Wrapper.GetChildIframeText().Replace("<p>", "").Replace("</p>", "");
        }

        public static string GetParentFrameText()
        {
            var frame1Wrapper = new NestedFrameWrapper();

            return frame1Wrapper.GetParentFrameText().Replace("<p>", "").Replace("</p>", "");
        }

        public static List<string> GetFrameTexts()
        {
            List<string> frameTexts = new List<string>();

            var bigTextList = GetBigFrameTextPair();
            var smallTextList = GetSmallFrameTextPair();

            frameTexts.Add(bigTextList);
            frameTexts.Add(smallTextList);

            return frameTexts;
        }
    }
}

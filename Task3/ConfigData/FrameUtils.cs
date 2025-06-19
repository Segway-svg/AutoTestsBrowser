using Task3.PageObject.Pages;

namespace Task3.ConfigData
{
    public static class FrameUtils
    {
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
            var frameWrapper = new FramesWrapper();

            List<string> frameTexts = new List<string>();

            var bigTextList = frameWrapper.GetBigFrameTextPair();
            var smallTextList = frameWrapper.GetSmallFrameTextPair();

            frameTexts.Add(bigTextList);
            frameTexts.Add(smallTextList);

            return frameTexts;
        }
    }
}

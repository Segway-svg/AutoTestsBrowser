using OpenQA.Selenium;
using Task3.ConfigData.Configuration;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class AlertsFrameWindowPage : BasePage
    {
        private By AlertsFrameWindowPageUniqueElement => By.XPath("//*[@id='app']//*[@class='left-pannel']");
        private TextBlock ConfirmTextElement => new TextBlock(By.XPath("//*[@id='confirmResult']"));
        private TextBlock PromptResultTextElement => new TextBlock(By.XPath("//*[@id='promptResult']"));
        private Button AlertsTabButton => new Button(By.XPath("//*[@id='item-1']//*[@class='text' and text()='Alerts']"));
        private Button FramesTabButton => new Button(By.XPath("//*[@id='item-2']//*[@class='text' and text()='Frames']"));
        private Button NestedFramesTabButton => new Button(By.XPath("//*[@id='item-3']//*[@class='text' and text()='Nested Frames']"));
        private Button PromptButton => new Button(By.XPath("//*[@id='promtButton']"));
        private Button AlertsClickMeButton => new Button(By.XPath("//*[@id='alertButton']"));
        private Button ConfirmButton => new Button(By.XPath("//*[@id='confirmButton']"));
        private Alert AlertForm { get; set; } = new Alert();
        private Alert AlertTextForm { get; set; } = new Alert();
        private const string YouEnteredStr = "You entered ";

        public bool IsAlertsFrameWindowPageOpened()
        {
            return IsPageOpened(AlertsFrameWindowPageUniqueElement, ConfigReader.DefaultWaitTimeout);
        }

        public void ClickAlertsTab()
        {
            AlertsTabButton.Click(ConfigReader.DefaultWaitTimeout);
        }

        public void ClickNestedFramesTab()
        {
            NestedFramesTabButton.Click(ConfigReader.DefaultWaitTimeout);
        }

        public void ClickFramesTab()
        {
            FramesTabButton.Click(ConfigReader.DefaultWaitTimeout);
        }

        public void ClickAlertsClickMeButton()
        {
            AlertsClickMeButton.Click(ConfigReader.DefaultWaitTimeout);
        }

        public void ClickConfirmButton()
        {
            ConfirmButton.Click(ConfigReader.DefaultWaitTimeout);
        }

        public void ClickPromptButton()
        {
            PromptButton.Click(ConfigReader.DefaultWaitTimeout);
        }

        public bool IsAlertsFormClicked()
        {
            var alertText = AlertForm.GetText(ConfigReader.FormWaitTimeout);

            return alertText == "You clicked a button";
        }

        public void ClickAlertOk()
        {
            AlertForm.ClickOk(ConfigReader.FormWaitTimeout);
        }

        public void ClickConfirmAlert()
        {
            AlertForm.ClickOk(ConfigReader.FormWaitTimeout);
        }

        public bool IsAlertClosed()
        {
            return !AlertForm.IsPresent(ConfigReader.FormWaitTimeout);
        }

        public bool IsConfirmAlertClicked()
        {
            if (ConfirmTextElement.GetText(ConfigReader.FormWaitTimeout) == "You selected Ok")
                return true;

            return false;
        }

        public bool IsAlertTextFormOpened()
        {
            if (AlertTextForm.GetText(ConfigReader.FormWaitTimeout) == "Please enter your name")
                return true;

            return false;
        }
        public string EnterText()
        {
            return AlertTextForm.EnterText(ConfigReader.FormWaitTimeout);
        }

        public string GetEnteredTextResult()
        {
            return PromptResultTextElement.GetText(ConfigReader.DefaultWaitTimeout).Replace(YouEnteredStr, "");
        }

        public string GetFrameWrapperText()
        {
            var frame1Wrapper = new NestedFrameWrapper();

            return frame1Wrapper.GetChildIframeText(ConfigReader.FindElementWaitTimeout).Replace("<p>", "").Replace("</p>", "");
        }

        public string GetParentFrameText()
        {
            var frame1Wrapper = new NestedFrameWrapper();

            return frame1Wrapper.GetParentFrameText(ConfigReader.FindElementWaitTimeout).Replace("<p>", "").Replace("</p>", "");
        }

        public List<string> GetFrameTexts()
        {
            var frameWrapper = new FramesWrapper();
            
            List<string> frameTexts = new List<string>();

            var bigTextList = frameWrapper.GetBigFrameTextPair(ConfigReader.FindElementWaitTimeout);
            var smallTextList = frameWrapper.GetSmallFrameTextPair(ConfigReader.FindElementWaitTimeout);

            frameTexts.Add(bigTextList);
            frameTexts.Add(smallTextList);

            return frameTexts;
        }
    }
}
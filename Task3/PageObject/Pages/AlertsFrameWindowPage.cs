using OpenQA.Selenium;
using Task3.ConfigData.Configuration;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class AlertsFrameWindowPage : BasePage
    {
        private By alertsFrameWindowPageUniqueElement => By.XPath("//*[@id='app']//*[@class='left-pannel']");
        private TextBlock confirmTextElement => new TextBlock(By.XPath("//*[@id='confirmResult']"));
        private TextBlock promptResultTextElement => new TextBlock(By.XPath("//*[@id='promptResult']"));
        private Button alertsTabButton => new Button(By.XPath("//*[@id='item-1']//*[@class='text' and text()='Alerts']"));
        private Button framesTabButton => new Button(By.XPath("//*[@id='item-2']//*[@class='text' and text()='Frames']"));
        private Button nestedFramesTabButton => new Button(By.XPath("//*[@id='item-3']//*[@class='text' and text()='Nested Frames']"));
        private Button promptButton => new Button(By.XPath("//*[@id='promtButton']"));
        private Button alertsClickMeButton => new Button(By.XPath("//*[@id='alertButton']"));
        private Button ConfirmButton => new Button(By.XPath("//*[@id='confirmButton']"));
        private Alert alertForm { get; set; } = new Alert();
        private Alert alertTextForm { get; set; } = new Alert();

        public bool IsAlertsFrameWindowPageOpened()
        {
            return IsPageOpened(alertsFrameWindowPageUniqueElement, ConfigReader.DefaultWaitTimeout);
        }

        public void ClickAlertsTab()
        {
            alertsTabButton.Click(ConfigReader.DefaultWaitTimeout);
        }

        public void ClickNestedFramesTab()
        {
            nestedFramesTabButton.Click(ConfigReader.DefaultWaitTimeout);
        }

        public void ClickFramesTab()
        {
            framesTabButton.Click(ConfigReader.DefaultWaitTimeout);
        }

        public void ClickAlertsClickMeButton()
        {
            alertsClickMeButton.Click(ConfigReader.DefaultWaitTimeout);
        }

        public void ClickConfirmButton()
        {
            ConfirmButton.Click(ConfigReader.DefaultWaitTimeout);
        }

        public void ClickPromptButton()
        {
            promptButton.Click(ConfigReader.DefaultWaitTimeout);
        }

        public bool IsAlertsFormClicked()
        {
            var alertText = alertForm.GetText(ConfigReader.FormWaitTimeout);

            return alertText == "You clicked a button";
        }

        public void ClickAlertOk()
        {
            alertForm.ClickOk(ConfigReader.FormWaitTimeout);
        }

        public void ClickConfirmAlert()
        {
            alertForm.ClickOk(ConfigReader.FormWaitTimeout);
        }

        public bool IsAlertClosed()
        {
            return !alertForm.IsPresent(ConfigReader.FormWaitTimeout);
        }

        public bool IsConfirmAlertClicked()
        {
            if (confirmTextElement.GetText(ConfigReader.FormWaitTimeout) == "You selected Ok")
                return true;

            return false;
        }

        public bool IsAlertTextFormOpened()
        {
            if (alertTextForm.GetText(ConfigReader.FormWaitTimeout) == "Please enter your name")
                return true;

            return false;
        }
        public string EnterText()
        {
            return alertTextForm.EnterText(ConfigReader.FormWaitTimeout);
        }

        public string GetEnteredTextResult()
        {
            return promptResultTextElement.GetText(ConfigReader.DefaultWaitTimeout);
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
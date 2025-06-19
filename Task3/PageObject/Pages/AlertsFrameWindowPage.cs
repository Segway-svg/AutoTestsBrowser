using OpenQA.Selenium;
using Task3.ConfigData.Configuration;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class AlertsFrameWindowPage : BasePage
    {
        public AlertsFrameWindowPage() 
        {
            UniquePageLocator = By.XPath("//*[@id='app']//*[@class='left-pannel']");

        }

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

        public void ClickAlertsTab()
        {
            AlertsTabButton.Click();
        }

        public void ClickNestedFramesTab()
        {
            NestedFramesTabButton.Click();
        }

        public void ClickFramesTab()
        {
            FramesTabButton.Click();
        }

        public void ClickAlertsClickMeButton()
        {
            AlertsClickMeButton.Click();
        }

        public void ClickConfirmButton()
        {
            ConfirmButton.Click();
        }

        public void ClickPromptButton()
        {
            PromptButton.Click();
        }

        public bool IsAlertsFormClicked()
        {
            var alertText = AlertForm.GetText();

            return alertText == "You clicked a button";
        }

        public void ClickAlertOk()
        {
            AlertForm.ClickOk();
        }

        public void ClickConfirmAlert()
        {
            AlertForm.ClickOk();
        }

        public bool IsAlertClosed()
        {
            return !AlertForm.IsPresent();
        }

        public bool IsConfirmAlertClicked()
        {
            if (ConfirmTextElement.GetText() == "You selected Ok")
                return true;

            return false;
        }

        public bool IsAlertTextFormOpened()
        {
            if (AlertTextForm.GetText() == "Please enter your name")
                return true;

            return false;
        }
        public string EnterText()
        {
            return AlertTextForm.EnterText();
        }

        public string GetEnteredTextResult()
        {
            return PromptResultTextElement.GetText().Replace(YouEnteredStr, "");
        }
    }
}
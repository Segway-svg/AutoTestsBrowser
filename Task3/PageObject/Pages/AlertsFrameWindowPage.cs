using OpenQA.Selenium;
using Task3.ConfigData.Utils;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class AlertsFrameWindowPage : BasePage
    {
        public AlertsFrameWindowPage()
        {
            UniquePageLocator = By.XPath("//*[@id='app']//*[@class='left-pannel']");
            Name = nameof(AlertsFrameWindowPage);
        }

        private TextBlock ConfirmTextElement => new TextBlock(By.XPath("//*[@id='confirmResult']"));
        private TextBlock PromptResultTextElement => new TextBlock(By.XPath("//*[@id='promptResult']"));
        private Button AlertsTabButton => new Button(By.XPath("//*[@id='item-1']//*[@class='text' and text()='Alerts']"));
        private Button FramesTabButton => new Button(By.XPath("//*[@id='item-2']//*[@class='text' and text()='Frames']"));
        private Button NestedFramesTabButton => new Button(By.XPath("//*[@id='item-3']//*[@class='text' and text()='Nested Frames']"));
        private Button PromptButton => new Button(By.XPath("//*[@id='promtButton']"));
        private Button AlertsClickMeButton => new Button(By.XPath("//*[@id='alertButton']"));
        private Button ConfirmButton => new Button(By.XPath("//*[@id='confirmButton']"));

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

        public bool IsPromptButtonDisplayed()
        {
            return PromptButton.IsDisplayed();
        }

        public void ClickPromptButton()
        {
            PromptButton.Click();
        }

        public bool IsConfirmAlertClicked(string selectedOkCheck)
        {
            if (ConfirmTextElement.GetText() == selectedOkCheck)
                return true;

            return false;
        }

        public bool IsAlertTextFormOpened(string enterNameCheck)
        {
            if (AlertUtil.GetText() == enterNameCheck)
                return true;

            return false;
        }

        public string GetEnteredTextResult()
        {
            return PromptResultTextElement.GetText().Replace(YouEnteredStr, "");
        }
    }
}
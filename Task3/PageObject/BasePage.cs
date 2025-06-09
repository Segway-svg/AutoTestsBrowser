using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using Task3.ConfigData;

namespace Task3.PageObject
{
    public class BasePage
    {
        private WebDriverWait GetWebDriverWait(int seconds)
        {
            return new WebDriverWait(DriverFactory.GetBrowser(), TimeSpan.FromSeconds(seconds));
        }

        protected bool IsPageOpened(By locator, int seconds)
        {
            var wait = GetWebDriverWait(seconds);

            return wait.Until(o => DriverFactory.GetBrowser().FindElement(locator)).Displayed;
        }

        protected bool IsFormOpened(int seconds)
        {
            var wait = GetWebDriverWait(seconds);

            try
            {
                wait.Until(ExpectedConditions.AlertIsPresent());

                var alert = DriverFactory.GetBrowser().SwitchTo().Alert();

                var text = alert.Text;

                if (text == "You clicked a button" && alert != null)
                    return true;

                return false;
            }
            catch (NoAlertPresentException)
            {
                return false;
            }
        }

        protected IWebElement GetElement(By locator, int seconds)
        {
            var wait = GetWebDriverWait(seconds);

            return wait.Until(o => DriverFactory.GetBrowser().FindElement(locator));
        }

        protected List<IWebElement> GetElements(By locator, int seconds)
        {
            var wait = GetWebDriverWait(seconds);

            return wait.Until(o => DriverFactory.GetBrowser().FindElements(locator)).ToList();
        }
    }
}

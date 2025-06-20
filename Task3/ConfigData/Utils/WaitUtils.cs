using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using Task3.ConfigData.Configuration;

namespace Task3.ConfigData.Utils
{
    public static class WaitUtils
    {
        public static WebDriverWait GetWebDriverWait(int seconds)
        {
            return new WebDriverWait(DriverFactory.GetInstance(), TimeSpan.FromSeconds(seconds));
        }

        public static IWebElement FindElement(By locator)
        {
            var wait = GetWebDriverWait(ConfigManager.AppConfig.FindElementWaitTimeout);

            return wait.Until(drv => drv.FindElement(locator));
        }

        public static List<IWebElement> FindElements(By locator)
        {
            var wait = GetWebDriverWait(ConfigManager.AppConfig.FindElementWaitTimeout);

            return wait.Until(drv => drv.FindElements(locator)).ToList();
        }

        public static void WaitUntilClickable(By locator)
        {
            var wait = GetWebDriverWait(ConfigManager.AppConfig.FindElementWaitTimeout);

            wait.Until(ExpectedConditions.ElementToBeClickable(By.Id("promtButton")));
        }

        public static bool IsAlertExist()
        {
            var wait = GetWebDriverWait(ConfigManager.AppConfig.FindElementWaitTimeout);
            wait.Until(drv =>
            {
                var alert = DriverFactory.GetInstance().SwitchTo().Alert();
                return alert != null;
            });

            return false;
        }

        public static IAlert WaitAlert()
        {
            var wait = new WebDriverWait(
                DriverFactory.GetInstance(),
                TimeSpan.FromSeconds(ConfigManager.AppConfig.FindElementWaitTimeout)
            );

            try
            {
                return wait.Until(drv =>
                {
                    try
                    {
                        return drv.SwitchTo().Alert();
                    }
                    catch (NoAlertPresentException)
                    {
                        return null;
                    }
                });
            }
            catch (WebDriverTimeoutException)
            {
                return null;
            }
        }
    }
}
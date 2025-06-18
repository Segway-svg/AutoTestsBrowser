using OpenQA.Selenium.Support.UI;

namespace Task3.ConfigData
{
    public static class WaitUtils
    {
        public static WebDriverWait GetWebDriverWait(int seconds)
        {
            return new WebDriverWait(DriverFactory.GetInstance(), TimeSpan.FromSeconds(seconds));
        }
    }
}

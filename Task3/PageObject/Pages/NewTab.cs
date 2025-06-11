using OpenQA.Selenium;
using Task3.ConfigData;
using Task3.ConfigData.Configuration;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class NewTab : BasePage
    {
        private TextBlock newTabUnique => new TextBlock(By.XPath("//*[@id=\"sampleHeading\"]"));

        public bool IsPageOpened()
        {
            var newTabElement = newTabUnique.FindElement(ConfigReader.FindElementWaitTimeout);

            if (newTabElement != null)
                return true;

            return false;
        }

        //public override bool IsPageOpened(By locator, int seconds)
        //{
        //    var childWindows = GetWindowHandles();

        //    if (childWindows.Count > 1)
        //    {
        //        var newTab = DriverFactory.GetBrowser().SwitchTo().Window(childWindows.LastOrDefault());

        //        var newTabElement = GetElement(newTabUniqueElement, ConfigReader.FindElementWaitTimeout);

        //        if (newTabElement != null)
        //            return true;

        //        return false;
        //    }

        //    return false;
        //}

        //public void CloseNewTab()
        //{
        //    DriverFactory.GetBrowser().Close();

        //    var currentWindow = DriverFactory.GetBrowser().WindowHandles.FirstOrDefault();

        //    DriverFactory.GetBrowser().SwitchTo().Window(currentWindow);
        //}
    }
}

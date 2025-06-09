using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task3.ConfigData;

namespace Task3.PageObject.Pages
{
    public class AlertsFrameWindowPage : BasePage
    {
        private By alertsFrameWindowPageUniqueElement => By.XPath("//*[@id=\"app\"]//*[@class='left-pannel']");

        public bool IsAlertsFrameWindowPageOpened()
        {
            return IsPageOpened(alertsFrameWindowPageUniqueElement, ConfigReader.FindElementWaitTimeout);
        }

    }
}
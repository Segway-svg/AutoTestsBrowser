using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task3.ConfigData;

namespace Task3.PageObject.Pages
{
    public class MainPage : BasePage
    {
        private By mainPageUniqueElement => By.XPath("//*[@class='category-cards']");

        public bool IsMainPageOpened()
        {
            return IsPageOpened(mainPageUniqueElement, ConfigReader.MainPageWaitTimeout);
        }



    }
}

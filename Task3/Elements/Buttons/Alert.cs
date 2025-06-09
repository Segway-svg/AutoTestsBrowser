using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task3.ConfigData;
using static System.Net.Mime.MediaTypeNames;

namespace Task3.Elements.Buttons
{
    public class Alert : BaseElement
    {
        public Alert() : base(null) { }

        private IAlert GetCurrentAlert(int seconds)
        {
           try
            {
                var wait = GetWebDriverWait(seconds);
                return wait.Until(driver => 
                {
                    try
                    {
                        return driver.SwitchTo().Alert();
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

        public override string GetText(int seconds)
        {
            try
            {
                var alert = GetCurrentAlert(seconds);

                return alert.Text;
            }
            catch (NoAlertPresentException)
            {
                return string.Empty;
            }
        }

        public void ClickOk(int seconds)
        {
            var alert = GetCurrentAlert(seconds);
            alert.Accept();
        }

        public bool IsPresent(int seconds)
        {
            if (GetCurrentAlert(seconds) == null)
                return false;

            return true;
        }

        public string EnterText(int seconds)
        {
            var guid = Guid.NewGuid().ToString();

            var alert = GetCurrentAlert(seconds);

            alert.SendKeys(guid);

            return guid;
        }
    }
}

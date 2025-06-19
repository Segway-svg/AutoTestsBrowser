using OpenQA.Selenium;
using Task3.ConfigData;
using Task3.ConfigData.Configuration;
using Task3.ConfigData.Logger;

namespace Task3.Elements.Buttons
{
    public class Alert : BaseElement
    {
        public Alert() : base(null) { }

        private IAlert GetCurrentAlert()
        {
            try
            {
                var wait = WaitUtils.GetWebDriverWait(ConfigDataReader.ConfigData.DefaultWaitTimeout);
                return wait.Until(driver =>
                {
                    try
                    {
                        return driver.SwitchTo().Alert();
                    }
                    catch (NoAlertPresentException)
                    {
                        FileLogger.Log("Ошибка переключения вкладки");
                        return null;
                    }
                });
            }
            catch (WebDriverTimeoutException)
            {
                FileLogger.Log("Ошибка, не найдена текущая вкладка");
                return null;
            }
        }

        public override string GetText()
        {
            try
            {
                var alert = GetCurrentAlert();

                return alert.Text;
            }
            catch (NoAlertPresentException)
            {
                FileLogger.Log("Не найден текст");
                return string.Empty;
            }
        }

        public void ClickOk()
        {
            var alert = GetCurrentAlert();
            alert.Accept();
        }

        public bool IsPresent()
        {
            if (GetCurrentAlert() == null)
            {
                FileLogger.Log("Не найден элемент");
                return false;
            }

            return true;
        }

        public string EnterText()
        {
            var guid = Guid.NewGuid().ToString();

            var alert = GetCurrentAlert();

            alert.SendKeys(guid);

            return guid;
        }
    }
}

using OpenQA.Selenium;
using Task3.ConfigData;
using Task3.ConfigData.Logger;

namespace Task3.Elements.Buttons
{
    public class Alert : BaseElement
    {
        public Alert() : base(null) { }

        private IAlert GetCurrentAlert(int seconds)
        {
            try
            {
                var wait = WaitUtils.GetWebDriverWait(seconds);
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

        public override string GetText(int seconds)
        {
            try
            {
                var alert = GetCurrentAlert(seconds);

                return alert.Text;
            }
            catch (NoAlertPresentException)
            {
                FileLogger.Log("Не найден текст");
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
            {
                FileLogger.Log("Не найден элемент");
                return false;
            }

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

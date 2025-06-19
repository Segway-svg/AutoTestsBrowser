using OpenQA.Selenium;
using Task3.ConfigData.Configuration;
using Task3.ConfigData.Logger;

namespace Task3.ConfigData
{
    public static class AlertUtil
    {
        private static IAlert GetCurrentAlert()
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

        public static string GetText()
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

        public static void ClickOk()
        {
            var alert = GetCurrentAlert();
            alert.Accept();
        }

        public static bool IsPresent()
        {
            if (GetCurrentAlert() == null)
            {
                FileLogger.Log("Не найден элемент");
                return false;
            }

            return true;
        }

        public static void SendKeys(string text)
        {
            var alert = GetCurrentAlert();

            alert.SendKeys(text);
        }
    }
}
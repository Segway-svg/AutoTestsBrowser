using OpenQA.Selenium;
using Task3.ConfigData.Configuration;
using Task3.ConfigData.Logger;

namespace Task3.ConfigData
{
    public static class AlertUtil
    {
        private const string Name = nameof(AlertUtil);

        private static IAlert SwitchToAlert()
        {
            try
            {
                var wait = WaitUtils.GetWebDriverWait(ConfigManager.AppConfig.DefaultWaitTimeout);
                return wait.Until(driver =>
                {
                    try
                    {
                        return driver.SwitchTo().Alert();
                    }
                    catch (NoAlertPresentException)
                    {
                        FileLogger.Log($"Класс: {Name}, Ошибка переключения вкладки");
                        return null;
                    }
                });
            }
            catch (WebDriverTimeoutException)
            {
                FileLogger.Log($"Класс: {Name}, Ошибка, не найдена текущая вкладка");
                return null;
            }
        }

        public static string GetText()
        {
            try
            {
                var alert = SwitchToAlert();

                return alert.Text;
            }
            catch (NoAlertPresentException)
            {
                FileLogger.Log($"Класс: {Name}, Не найден текст");
                return string.Empty;
            }
        }

        public static void ClickOk()
        {
            var alert = SwitchToAlert();
            alert.Accept();
        }

        public static bool IsPresent()
        {
            if (SwitchToAlert() == null)
            {
                FileLogger.Log($"Класс: {Name}, Не найден элемент");
                return false;
            }

            return true;
        }

        public static void SendKeys(string text)
        {
            var alert = SwitchToAlert();

            alert.SendKeys(text);
        }
    }
}
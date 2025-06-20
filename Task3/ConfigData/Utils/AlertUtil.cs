using OpenQA.Selenium;
using Task3.ConfigData.Configuration;
using Task3.ConfigData.Logger;

namespace Task3.ConfigData.Utils
{
    public static class AlertUtil
    {
        private const string Name = nameof(AlertUtil);

        private static IAlert SwitchToAlert()
        {
            var alert = WaitUtils.WaitAlert();

            if (alert == null)
            {
                FileLogger.Log($"Класс: {Name}, Ошибка переключения Alert-а");
                throw new NoAlertPresentException("Alert not found within the timeout.");
            }

            return alert;
        }

        public static string GetText()
        {
            return SwitchToAlert().Text;
        }

        public static void ClickOk()
        {
            SwitchToAlert().Accept();
        }

        public static bool IsAlertPresent()
        {
            return WaitUtils.WaitAlert() != null;
        }

        public static void SendKeys(string text)
        {
            FileLogger.Log($"Клаcc {Name}, {ConfigManager.TestData.EnteringData}");
            SwitchToAlert().SendKeys(text);
        }
    }
}
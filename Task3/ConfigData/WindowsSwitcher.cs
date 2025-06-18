namespace Task3.ConfigData
{
    public static class WindowsSwitcher
    {
        private static List<string> GetWindowHandles()
        {
            var curWindow = DriverFactory.GetInstance().CurrentWindowHandle;

            var childWindows = DriverFactory.GetInstance().WindowHandles;

            return childWindows.ToList();
        }

        public static void SwitchToNewTab()
        {
            var childWindows = GetWindowHandles();

            if (childWindows.Count > 1)
            {
                var newTab = DriverFactory.GetInstance().SwitchTo().Window(childWindows.LastOrDefault());
            }
        }

        public static void SwitchToPreviousTab()
        {
            var childWindows = GetWindowHandles();

            if (childWindows.Count > 1)
            {
                var newTab = DriverFactory.GetInstance().SwitchTo().Window(childWindows[childWindows.Count - 2]);
            }
        }

        public static void CloseNewTab()
        {
            DriverFactory.GetInstance().Close();

            var currentWindow = DriverFactory.GetInstance().WindowHandles.FirstOrDefault();

            DriverFactory.GetInstance().SwitchTo().Window(currentWindow);
        }
    }
}

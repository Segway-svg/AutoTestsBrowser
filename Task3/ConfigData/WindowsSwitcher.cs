namespace Task3.ConfigData
{
    public static class WindowsSwitcher
    {
        private static List<string> GetWindowHandles()
        {
            var curWindow = DriverFactory.GetBrowser().CurrentWindowHandle;

            var childWindows = DriverFactory.GetBrowser().WindowHandles;

            return childWindows.ToList();
        }

        public static void SwitchToNewTab()
        {
            var childWindows = GetWindowHandles();

            if (childWindows.Count > 1)
            {
                var newTab = DriverFactory.GetBrowser().SwitchTo().Window(childWindows.LastOrDefault());
            }
        }

        public static void SwitchToPreviousTab()
        {
            var childWindows = GetWindowHandles();

            if (childWindows.Count > 1)
            {
                var newTab = DriverFactory.GetBrowser().SwitchTo().Window(childWindows[childWindows.Count - 2]);
            }
        }

        public static void CloseNewTab()
        {
            DriverFactory.GetBrowser().Close();

            var currentWindow = DriverFactory.GetBrowser().WindowHandles.FirstOrDefault();

            DriverFactory.GetBrowser().SwitchTo().Window(currentWindow);
        }
    }
}

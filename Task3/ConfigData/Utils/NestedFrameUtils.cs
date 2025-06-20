namespace Task3.ConfigData.Utils
{
    public static class NestedFrameUtils
    {
        public static void EnterFrame(string frameId)
        {
            DriverFactory.GetInstance().SwitchTo().Frame(frameId);
        }

        public static void ExitFrame()
        {
            DriverFactory.GetInstance().SwitchTo().DefaultContent();
        }
    }
}

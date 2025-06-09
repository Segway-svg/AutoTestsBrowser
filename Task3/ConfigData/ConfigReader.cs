using Microsoft.Extensions.Configuration;

namespace Task3.ConfigData
{
    public static class ConfigReader
    {
        public static string Url { get; set; }
        public static string Browser { get; set; }
        public static int MainPageWaitTimeout { get; set; }
        public static int FindElementWaitTimeout { get; set; }
        public static int FormWaitTimeout { get; set; }
        public static int DefaultWaitTimeout { get; set; }

        public static void ConfigureData()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json").Build();

            var section = config.GetSection("ConfigData");

            var configDataJsonParsed = section.Get<ConfigData>();

            Url = configDataJsonParsed.Url;
            Browser = configDataJsonParsed.Browser;
            MainPageWaitTimeout = configDataJsonParsed.MainPageWaitTimeout;
            FindElementWaitTimeout = configDataJsonParsed.FindElementWaitTimeout;
            DefaultWaitTimeout = configDataJsonParsed.DefaultWaitTimeout;
        }
    }
}

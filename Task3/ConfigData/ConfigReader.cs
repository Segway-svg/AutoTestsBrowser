using Microsoft.Extensions.Configuration;

namespace Task3.ConfigData
{
    public static class ConfigReader
    {
        public static string Url { get; set; }
        public static int Browser { get; set; }

        public static void ConfigureSteamData()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json").Build();

            var section = config.GetSection("ConfigDataJsonParsed");

            var configDataJsonParsed = section.Get<ConfigDataJsonParsed>();

            Url = configDataJsonParsed.Url;
            
        }
    }
}

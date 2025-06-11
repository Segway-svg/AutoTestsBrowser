using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Task3.ConfigData.DtoObjects;
using Task3.ConfigData.Logger;

namespace Task3.ConfigData.Configuration
{
    public static class ConfigReader
    {
        public static string Url { get; set; }
        public static string Browser { get; set; }
        public static int MainPageWaitTimeout { get; set; }
        public static int FindElementWaitTimeout { get; set; }
        public static int FormWaitTimeout { get; set; }
        public static int DefaultWaitTimeout { get; set; }
        public static string Name { get; set; }
        public static string LastName { get; set; }
        public static string Email { get; set; }
        public static string Age { get; set; }
        public static string Salary { get; set; }
        public static string Department { get; set; }
        public static string LogFilePath { get; set; }


        public static IConfigurationRoot GetConfig()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json").Build();

            return config;
        }

        public static IEnumerable<TestDataDto> GetTestDataFromJson()
        {
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");

            if (!File.Exists(path))
                throw new FileNotFoundException($"JSON file not found: {path}");

            var json = File.ReadAllText(path);

            var root = JsonConvert.DeserializeObject<RootConfig>(json);

            return root?.TestData ?? new List<TestDataDto>();
        }

        public static void ConfigureData()
        {
            var config = GetConfig();

            var section = config.GetSection("ConfigData");

            var configDataJsonParsed = section.Get<ConfigDataDto>();

            Url = configDataJsonParsed.Url;
            Browser = configDataJsonParsed.Browser;
            MainPageWaitTimeout = configDataJsonParsed.MainPageWaitTimeout;
            FindElementWaitTimeout = configDataJsonParsed.FindElementWaitTimeout;
            DefaultWaitTimeout = configDataJsonParsed.DefaultWaitTimeout;
            LogFilePath = configDataJsonParsed.LogFilePath;

            var testDataJsonParsed = section.Get<TestDataDto>();

            Name = testDataJsonParsed.Name;
            LastName = testDataJsonParsed.LastName;
            Email = testDataJsonParsed.Email;
            Age = testDataJsonParsed.Age;
            Salary = testDataJsonParsed.Salary;
            Department = testDataJsonParsed.Department;

            LogFilePath = configDataJsonParsed.LogFilePath ?? "logs/test.log";
            FileLogger.Initialize(LogFilePath);
        }
    }
}

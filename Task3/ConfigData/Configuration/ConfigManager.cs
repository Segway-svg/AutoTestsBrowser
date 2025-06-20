using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task3.ConfigData.DtoObjects;
using Task3.ConfigData.DtoObjects.TestData;

namespace Task3.ConfigData.Configuration
{
    public static class ConfigManager
    {
        private static IConfigurationRoot _configuration;
        private static ConfigDataDto _appConfig;
        private static TestDataDto _testData;

        static ConfigManager()
        {
            LoadConfiguration();
        }

        private static void LoadConfiguration()
        {
            _configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("ConfigData.json")
                .AddJsonFile("TestData.json")
                .Build();
        }

        public static ConfigDataDto AppConfig => _appConfig ??= GetAppConfig();
        public static TestDataDto TestData => _testData ??= GetTestData();

        private static ConfigDataDto GetAppConfig()
        {
            var section = _configuration.GetSection("ConfigData");
            return new ConfigDataDto()
            {
                Url = section["Url"],
                Browser = section["Browser"],
                MainPageWaitTimeout = int.Parse(section["MainPageWaitTimeout"]),
                FindElementWaitTimeout = int.Parse(section["FindElementWaitTimeout"]),
                FormWaitTimeout = int.Parse(section["FormWaitTimeout"]),
                DefaultWaitTimeout = int.Parse(section["DefaultWaitTimeout"]),
                LogFilePath = section["LogFilePath"]
            };
        }

        private static TestDataDto GetTestData()
        {
            return new TestDataDto()
            {
                InputInfo = _configuration.GetSection("InputInfo").Get<List<InputInfo>>(),
                ChildFrame = _configuration["ChildFrame"],
                ParentFrame = _configuration["ParentFrame"],
                ClickedAButton = _configuration["ClickedAButton"],
                SelectedOk = _configuration["SelectedOk"],
                PlsEnterName = _configuration["PlsEnterName"],
                EnteringData = _configuration["EnteringData"],
            };
        }
    }
}

//using Microsoft.Extensions.Configuration;
//using Task3.ConfigData.DtoObjects;

//namespace Task3.ConfigData.Configuration
//{
//    public static class ConfigDataReader
//    {
//        private static ConfigDataDto _configData = null;

//        public static ConfigDataDto ConfigData
//        {
//            get
//            {
//                return _configData ??= GetConfigDataJsonFile();
//            }
//        }

//        public static ConfigDataDto GetConfigDataJsonFile()
//        {
//            GetConfig();

//            var config = GetConfig();

//            var section = config.GetSection("ConfigData");

//            var configDataJsonParsed = section.Get<ConfigDataDto>();

//            return new ConfigDataDto()
//            {
//                Url = configDataJsonParsed.Url,
//                Browser = configDataJsonParsed.Browser,
//                MainPageWaitTimeout = configDataJsonParsed.MainPageWaitTimeout,
//                FindElementWaitTimeout = configDataJsonParsed.FindElementWaitTimeout,
//                FormWaitTimeout = configDataJsonParsed.FormWaitTimeout,
//                DefaultWaitTimeout = configDataJsonParsed.DefaultWaitTimeout,
//                LogFilePath = configDataJsonParsed.LogFilePath
//            };
//        }

//        public static IConfigurationRoot GetConfig()
//        {
//            var config = new ConfigurationBuilder()
//                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
//                .AddJsonFile("ConfigData.json").Build();

//            return config;
//        }
//    }
//}

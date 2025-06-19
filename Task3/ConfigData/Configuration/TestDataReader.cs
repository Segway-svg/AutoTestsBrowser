//using Microsoft.Extensions.Configuration;
//using OpenQA.Selenium.DevTools.V135.Runtime;
//using Task3.ConfigData.DtoObjects.TestData;

//namespace Task3.ConfigData.Configuration
//{
//    public class TestDataReader
//    {
//        private static TestDataDto _testData = null;

//        public static TestDataDto TestData
//        {
//            get
//            {
//                return _testData ??= GetTestDataJsonFile();
//            }
//        }

//        //public static List<InputInfo> GetInputInfo()
//        //{
//        //    return TestData.
//        //}

//        public static TestDataDto GetTestDataJsonFile()
//        {
//            GetConfig();

//            var config = GetConfig();

//            return new TestDataDto()
//            {
//                InputInfo = config.GetSection("InputInfo").Get<List<InputInfo>>(),
//                ChildFrame = config.GetSection("ChildFrame").Get<string>(),
//                ParentFrame = config.GetSection("ParentFrame").Get<string>(),
//                ClickedAButton = config.GetSection("ClickedAButton").Get<string>(),
//                SelectedOk = config.GetSection("SelectedOk").Get<string>(),
//                PlsEnterName = config.GetSection("PlsEnterName").Get<string>(),
//            };


//            //return config.GetSection("TestData").Get<List<TestDataDto>>();
//        }

//        public static IConfigurationRoot GetConfig()
//        {
//            var config = new ConfigurationBuilder()
//                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
//                .AddJsonFile("TestData.json").Build();

//            return config;
//        }
//    }
//}

using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Task3
{
	public static class Driver
	{
		private static ChromeDriver? ChromeInstance { get; set; }

		public static IWebDriver GetChromeInstance()
		{
			if (ChromeInstance == null)
			{
				var options = new ChromeOptions();

				options.AddArgument("--incognito");
				options.AddArgument("--lang=en-US");

				ChromeInstance = new ChromeDriver(options);
			}

			return ChromeInstance;
		}

		public static void ClearInstance()
		{
			Driver.GetChromeInstance().Quit();
			ChromeInstance = null;
		}
	}
}

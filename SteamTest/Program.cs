using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace SteamTest
{

    internal class Program
    {
        private static void Main(string[] args)
        {
            Driver driver = new Driver();
            var chromeInstance = driver.GetChromeInstance();

            chromeInstance.Navigate().GoToUrl("https://store.steampowered.com/");

            Console.ReadKey();
        }
    }
}
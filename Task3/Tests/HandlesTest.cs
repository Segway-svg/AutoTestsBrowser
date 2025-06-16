using NUnit.Framework.Internal;
using Task3.ConfigData;
using Task3.ConfigData.Configuration;
using Task3.ConfigData.Logger;
using Task3.PageObject.Pages;

namespace Task3.Tests
{
    public class HandlesTest : BaseTest
    {
        [Test]
        public void TestHandles()
        {
            MainPage mainPage = new MainPage();

            Assert.That(mainPage.IsMainPageOpened(), "Main page did not open");

            mainPage.ClickAlertsButton();

            ElementsPage elementsPage = new ElementsPage();

            elementsPage.ClickAlertsFrameWindowsTabButton();

            elementsPage.ClickNewTabButton();

            WindowsSwitcher.SwitchToNewTab();

            NewTab newTab = new NewTab();

            Assert.That(newTab.IsNewTabOpened(), "New Tab did not open");

            WindowsSwitcher.CloseNewTab();

            Assert.That(elementsPage.IsElementsPageOpened(), "New Tab did not close");

            elementsPage.ClickElementsTab();

            Assert.That(elementsPage.IsElementsPageOpened(), "New Tab did not close");

            elementsPage.ClickLinksTab();
            elementsPage.ClickHomeLink();

            WindowsSwitcher.SwitchToNewTab();

            MainPage newMainPage = new MainPage();

            newMainPage.IsMainPageOpened();

            WindowsSwitcher.SwitchToPreviousTab();

            Assert.That(elementsPage.IsElementsPageOpened(), "New Tab did not close");
        }
    }
}

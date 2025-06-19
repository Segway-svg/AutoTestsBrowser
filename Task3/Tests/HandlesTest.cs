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

            Assert.That(mainPage.IsPageOpened(), "Main page did not open");

            mainPage.ClickAlertsButton();

            ElementsPage elementsPage = new ElementsPage();

            LeftMenu leftMenu = new LeftMenu();

            leftMenu.ClickAlertsFrameWindowsTabButton();

            elementsPage.ClickNewTabButton();

            WindowsSwitcher.SwitchToNewTab();

            NewTab newTab = new NewTab();

            Assert.That(newTab.IsPageOpened(), "New Tab did not open");

            WindowsSwitcher.CloseNewTab();

            Assert.That(elementsPage.IsPageOpened(), "New Tab did not close");
            //Assert.That(elementsPage.IsElementsPageOpened(), "New Tab did not close");

            leftMenu.ClickElementsTab();

            Assert.That(elementsPage.IsPageOpened(), "New Tab did not close");

            leftMenu.IsPageOpened();

            leftMenu.ClickLinksTab();
            elementsPage.ClickHomeLink();

            WindowsSwitcher.SwitchToNewTab();

            MainPage newMainPage = new MainPage();

            newMainPage.IsPageOpened();

            WindowsSwitcher.SwitchToPreviousTab();

            Assert.That(elementsPage.IsPageOpened(), "New Tab did not close");
        }
    }
}

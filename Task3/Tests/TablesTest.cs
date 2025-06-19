using Task3.ConfigData.Configuration;
using Task3.ConfigData.DtoObjects.TestData;
using Task3.PageObject.Pages;

namespace Task3.Tests
{
    public class TablesTest : BaseTest
    {
        private static IEnumerable<InputInfo> GetTestDataFromJson() => TestDataReader.TestData.InputInfo;

        [Test]
        [TestCaseSource(nameof(GetTestDataFromJson))]
        public void TestAlerts(InputInfo testData)
        {
            MainPage mainPage = new MainPage();

            Assert.That(mainPage.IsPageOpened(), "Main page did not open");

            mainPage.ClickElementsButton();

            ElementsPage elementsPage = new ElementsPage();

            //Assert.That(elementsPage.IsElementsPageOpened(), "ElementsPage did not open");

            LeftMenu leftMenu = new LeftMenu();

            leftMenu.ClickWebTablesButton();

            //Assert.That(elementsPage.IsElementsWebTablesPageOpened(), "ElementsWebTablesPage did not open");

            elementsPage.ClickAddButton();

            RegistrationForm registrationForm = new RegistrationForm();

            registrationForm.FillTable(testData);

            registrationForm.ClickSubmit();

            var submittedRow = registrationForm.GetSubmittedRow();

            Assert.That(submittedRow.Equals(testData), "Test and Submitted data are different");
        }
    }
}

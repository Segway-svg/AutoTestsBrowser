using Task3.ConfigData;
using Task3.PageObject.Pages;

namespace Task3.Tests
{
    public class TablesTest : BaseTest
    {
        private static IEnumerable<TestData> GetTestDataFromJson() => ConfigReader.GetTestDataFromJson();

        [Test]
        [TestCaseSource(nameof(GetTestDataFromJson))]
        public void TestAlerts(TestData testData)
        {
            MainPage mainPage = new MainPage();

            Assert.That(mainPage.IsMainPageOpened(), "Main page did not open");

            mainPage.ClickElementsButton();

            ElementsPage elementsPage = new ElementsPage();

            Assert.That(elementsPage.IsElementsPageOpened(), "ElementsPage did not open");

            elementsPage.ClickWebTablesButton();

            Assert.That(elementsPage.IsElementsWebTablesPageOpened(), "ElementsWebTablesPage did not open");

            elementsPage.ClickAddButton();

            RegistrationForm registrationForm = new RegistrationForm();

            registrationForm.SendKeys(new TestData()
            {
                Name = testData.Name,
                LastName = testData.LastName,
                Email = testData.Email,
                Age = testData.Age,
                Department = testData.Department,
                Salary = testData.Salary,
            });

            registrationForm.ClickSubmit();

            var submittedRow = registrationForm.GetSubmittedRow();

            Assert.That(submittedRow.Equals(testData), "Test and Submitted data are different");

            Console.ReadKey();
        }
    }
}

using OpenQA.Selenium;
using Task3.ConfigData.Configuration;
using Task3.ConfigData.DtoObjects;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class RegistrationForm : BasePage
    {
        private RegistationField nameField { get; set; } = new RegistationField(By.XPath("//*[@id='firstName']"));
        private RegistationField lastNameField { get; set; } = new RegistationField(By.XPath("//*[@id='lastName']"));
        private RegistationField emailField { get; set; } = new RegistationField(By.XPath("//*[@id='userEmail']"));
        private RegistationField ageField { get; set; } = new RegistationField(By.XPath("//*[@id='age']"));
        private RegistationField salaryField { get; set; } = new RegistationField(By.XPath("//*[@id='salary']"));
        private RegistationField departmentField { get; set; } = new RegistationField(By.XPath("//*[@id='department']"));
        private string frameId { get; set; } = "//*[@id='app']";
        private Button submitButton { get; set; } = new Button(By.XPath("//*[@id='submit']"));
        private Table tableElement { get; set; } = new Table(By.XPath("//*[@class='rt-table']"));
        private Table tableRowsElement { get; set; } = new Table(By.XPath("//*[@class='rt-tr -even' or @class='rt-tr -odd']"));


        public void SendKeys(TestDataDto testData)
        {
            nameField.SendKeys(ConfigReader.FindElementWaitTimeout, testData.Name);
            lastNameField.SendKeys(ConfigReader.FindElementWaitTimeout, testData.LastName);
            emailField.SendKeys(ConfigReader.FindElementWaitTimeout, testData.Email);
            ageField.SendKeys(ConfigReader.FindElementWaitTimeout, testData.Age);
            salaryField.SendKeys(ConfigReader.FindElementWaitTimeout, testData.Salary);
            departmentField.SendKeys(ConfigReader.FindElementWaitTimeout, testData.Department);
        }

        public void ClickSubmit()
        {
            submitButton.Click(ConfigReader.FindElementWaitTimeout);
        }

        public TestDataDto GetSubmittedRow()
        {
            var submittedRow = tableRowsElement.GetSubmittedRow(ConfigReader.FindElementWaitTimeout);

            return submittedRow;
        }
    }
}

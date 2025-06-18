using OpenQA.Selenium;
using Task3.ConfigData.Configuration;
using Task3.ConfigData.DtoObjects;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class RegistrationForm : BasePage
    {
        private RegistationField NameField { get; set; } = new RegistationField(By.XPath("//*[@id='firstName']"));
        private RegistationField LastNameField { get; set; } = new RegistationField(By.XPath("//*[@id='lastName']"));
        private RegistationField EmailField { get; set; } = new RegistationField(By.XPath("//*[@id='userEmail']"));
        private RegistationField AgeField { get; set; } = new RegistationField(By.XPath("//*[@id='age']"));
        private RegistationField SalaryField { get; set; } = new RegistationField(By.XPath("//*[@id='salary']"));
        private RegistationField DepartmentField { get; set; } = new RegistationField(By.XPath("//*[@id='department']"));
        private string FrameId { get; set; } = "//*[@id='app']";
        private Button SubmitButton { get; set; } = new Button(By.XPath("//*[@id='submit']"));
        private Table TableElement { get; set; } = new Table(By.XPath("//*[@class='rt-table']"));
        private Table TableRowsElement { get; set; } = new Table(By.XPath("//*[@class='rt-tr -even' or @class='rt-tr -odd']"));


        public void FillTable(TestDataDto testData)
        {
            NameField.FillIn(ConfigReader.FindElementWaitTimeout, testData.Name);
            LastNameField.FillIn(ConfigReader.FindElementWaitTimeout, testData.LastName);
            EmailField.FillIn(ConfigReader.FindElementWaitTimeout, testData.Email);
            AgeField.FillIn(ConfigReader.FindElementWaitTimeout, testData.Age);
            SalaryField.FillIn(ConfigReader.FindElementWaitTimeout, testData.Salary);
            DepartmentField.FillIn(ConfigReader.FindElementWaitTimeout, testData.Department);
        }

        public void ClickSubmit()
        {
            SubmitButton.Click(ConfigReader.FindElementWaitTimeout);
        }

        public TestDataDto GetSubmittedRow()
        {
            var submittedRow = TableRowsElement.GetSubmittedRow(ConfigReader.FindElementWaitTimeout);

            return submittedRow;
        }
    }
}

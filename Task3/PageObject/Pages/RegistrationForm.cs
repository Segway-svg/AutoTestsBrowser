using OpenQA.Selenium;
using Task3.ConfigData.DtoObjects.TestData;
using Task3.Elements.Buttons;

namespace Task3.PageObject.Pages
{
    public class RegistrationForm : BasePage
    {
        public RegistrationForm()
        {
            Name = nameof(RegistrationForm);
        }
        private InputField NameField { get; set; } = new InputField(By.XPath("//*[@id='firstName']"));
        private InputField LastNameField { get; set; } = new InputField(By.XPath("//*[@id='lastName']"));
        private InputField EmailField { get; set; } = new InputField(By.XPath("//*[@id='userEmail']"));
        private InputField AgeField { get; set; } = new InputField(By.XPath("//*[@id='age']"));
        private InputField SalaryField { get; set; } = new InputField(By.XPath("//*[@id='salary']"));
        private InputField DepartmentField { get; set; } = new InputField(By.XPath("//*[@id='department']"));
        private string FrameId { get; set; } = "//*[@id='app']";
        private Button SubmitButton { get; set; } = new Button(By.XPath("//*[@id='submit']"));
        private Table TableElement { get; set; } = new Table(By.XPath("//*[@class='rt-table']"));
        private Table TableRowsElement { get; set; } = new Table(By.XPath("//*[@class='rt-tr -even' or @class='rt-tr -odd']"));

        public void FillTable(InputInfo inputInfo)
        {
            NameField.FillIn(inputInfo.Name);
            LastNameField.FillIn(inputInfo.LastName);
            EmailField.FillIn(inputInfo.Email);
            AgeField.FillIn(inputInfo.Age);
            SalaryField.FillIn(inputInfo.Salary);
            DepartmentField.FillIn(inputInfo.Department);
        }

        public void ClickSubmit()
        {
            SubmitButton.Click();
        }

        public InputInfo GetSubmittedRow()
        {
            var submittedRow = TableRowsElement.GetSubmittedRow();

            return submittedRow;
        }
    }
}

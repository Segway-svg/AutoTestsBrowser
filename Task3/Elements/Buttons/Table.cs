using OpenQA.Selenium;
using Task3.ConfigData.DtoObjects.TestData;
using Task3.ConfigData.Utils;

namespace Task3.Elements.Buttons
{
    public class Table : BaseElement
    {
        private const string rttd = "rt-td";

        public Table(By locator) : base(locator) { }

        public InputInfo GetSubmittedRow()
        {
            var rows = WaitUtils.FindElements(Locator);

            var testSubmitRow = rows.LastOrDefault();

            var elements = new List<IWebElement>(testSubmitRow.FindElements(By.ClassName(rttd)));

            return new InputInfo()
            {
                Name = elements[0].Text,
                LastName = elements[1].Text,
                Age = elements[2].Text,
                Email = elements[3].Text,
                Salary = elements[4].Text,
                Department = elements[5].Text,
            };
        }
    }
}

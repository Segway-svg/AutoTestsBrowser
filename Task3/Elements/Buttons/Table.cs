using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task3.ConfigData;

namespace Task3.Elements.Buttons
{
    public class Table : BaseElement
    {
        public Table(By locator) : base(locator) { }

        public void TableAction(int seconds)
        {
            var table = FindElement(seconds);
        }

        public TestData GetSubmittedRow(int seconds)
        {
            var rows = FindElements(seconds);

            var testSubmitRow = rows.LastOrDefault();

            var elements = new List<IWebElement>(testSubmitRow.FindElements(By.ClassName("rt-td")));


            return new TestData()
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

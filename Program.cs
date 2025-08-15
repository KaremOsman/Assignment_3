using Assignment_3;
using System.Globalization;
using static Assignment_3.Enums;

namespace Assignment_3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Array of Employees
            
            Employee[] employees = Employee.CreatEmployee();
            Employee.InsertData(employees);
            Employee.Sort(employees);
            Employee.Display(employees);
                
            
            #endregion
            // Console.WriteLine("\n ........BOOK Library....... \n");

            #region Book Library
            //Book[] books = new Book[3]
            //{
            //new PrintedBook("C# Programming", "John Doe", 123456, 300),
            //new EBook("Learning Python", "Jane Smith", 789012, 1.5f),
            //new PrintedBook("Java Fundamentals", "Alice Johnson", 345678, 450)
            //};
            //foreach (var book in books)
            //{
            //Console.WriteLine(book);
            //}

            #endregion



        }
    }
}

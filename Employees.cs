using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Assignment_3.Enums;

namespace Assignment_3
{
    internal class Employee
    {
        #region Employee Filds
        public int ID { get; set; }
        public string? Name { get; set; }
        public double Salary { get; set; }
        public HiringDate HireDate { get; set; }
        public Gender Gender { get; set; }
        public Permissions SecurityLevel { get; set; }

        #endregion

        #region Employee Consractors
        public Employee(int iD, string? name, double salary, HiringDate hireDate, Gender gender, Permissions securityLevel)
        {
            ID = iD;
            Name = name;
            SecurityLevel = securityLevel;
            Salary = salary;
            HireDate = hireDate;
            Gender = gender;
        }
        public Employee() 
        {
            HireDate = new HiringDate();
        }

        #endregion
         
        #region Employee Controls
        public static Employee[] CreatEmployee()
        {
            int size;
            bool valid;
            do
            {
                Console.WriteLine("Enter Number Of Employees");
                valid = int.TryParse(Console.ReadLine(), out size);
            }while (!valid);
            Console.Clear();
            if (size > 0)
            {
                Employee[] employees = new Employee[size];
                for (int i = 0; i < size; i++)
                {
                    employees[i] = new Employee();
                }
                return employees;
            }
            throw new ArgumentOutOfRangeException();
        }
        public static void InsertData(Employee[] employees)
        {
            for (int i = 0; i < employees.Length; i++)
            {
                Console.WriteLine($"Enter Data For Employee {i + 1}: ");

                bool Valid;
                do
                {
                    Console.WriteLine($"Enter Employee ID");
                    Valid = int.TryParse(Console.ReadLine(), out int ID);
                    employees[i].ID = ID;
                } while (!Valid);
                do
                {
                    Console.WriteLine("Enter Employee Name : ");
                    employees[i].Name = Console.ReadLine();
                } while (String.IsNullOrEmpty(employees[i].Name));
                do
                {
                    Console.WriteLine("Enter Employee Salary : ");
                    Valid = int.TryParse(Console.ReadLine(), out int salary);
                    employees[i].Salary = salary;
                } while (!(Valid && employees[i].Salary > 0 ) );
                int G;
                do
                {
                    Console.WriteLine("Enter Employee Gender (0) Male | (1) Female :");
                    Valid = int.TryParse(Console.ReadLine(), out G);
                    employees[i].Gender = (Gender)G;
                } while (!(Valid && Enum.IsDefined(typeof(Gender), G) ));
                int sp;
                do
                {
                    Console.WriteLine("Enter Employee Securty Level (from 1 : 31 ) : ");
                    Valid = int.TryParse(Console.ReadLine(), out sp);
                    employees[i].SecurityLevel = (Permissions)sp;
                } while (!(Valid && sp > 0 && sp < 32  ));
                int day, month, year;
                Console.WriteLine("Enter Employee Hiring Date : ");
                do
                {
                    Console.Write("Day: ");
                    Valid = int.TryParse(Console.ReadLine(), out day);
                    employees[i].HireDate.Day = day;
                } while (!Valid && day > 31 && day < 0);
                do
                {
                    Console.Write("Month: ");
                    Valid = int.TryParse(Console.ReadLine(), out month);
                    employees[i].HireDate.Month = month;
                } while (!Valid && month > 12);
                do
                {
                    Console.Write("Year: ");
                    Valid = int.TryParse(Console.ReadLine(), out year);
                    employees[i].HireDate.Year = year;
                } while (!Valid && year > 2020);
                Console.Clear();
            }

        }
        public static void Display(Employee[] employees)
        {
            foreach (Employee employee in employees)
            {
                Console.WriteLine("__________________________________________");
                Console.WriteLine($"\nData Of  {employee.Name} \n");
                Console.WriteLine(employee);

            }

        }
        public static void Sort(Employee[] employees)
        {
            Array.Sort(employees, (x, y) =>
            {
                if (x.HireDate.Year != y.HireDate.Year)
                    return x.HireDate.Year.CompareTo(y.HireDate.Year);
                if (x.HireDate.Month != y.HireDate.Month)
                    return x.HireDate.Month.CompareTo(y.HireDate.Month);
                return x.HireDate.Day.CompareTo(y.HireDate.Day);
            });
        }
        public override string ToString()
        {
            return $"ID: {ID},\t Name: {Name},\tGender:{Gender},\tSalary: {Salary:C},\tHireDate : {HireDate},\t Security Level: {SecurityLevel}";
        }

        #endregion

    }
}

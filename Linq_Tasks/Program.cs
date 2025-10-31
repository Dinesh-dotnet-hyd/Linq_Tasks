using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace EmployeeLINQDemo
{
    class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Branch { get; set; }
        public string Department { get; set; }
        public double Salary { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>()
            {
                new Employee { Id = 101, Name = "Arun", Branch = "Hyd", Department = "Admin", Salary = 48000 },
                new Employee { Id = 102, Name = "Bala", Branch = "Chn", Department = "Developer", Salary = 55000 },
                new Employee { Id = 103, Name = "Charan", Branch = "Pune", Department = "IT", Salary = 60000 },
                new Employee { Id = 104, Name = "Deepa", Branch = "Hyd", Department = "Developer", Salary = 47000 },
                new Employee { Id = 105, Name = "Esha", Branch = "Chn", Department = "IT", Salary = 62000 },
                new Employee { Id = 106, Name = "Farhan", Branch = "Pune", Department = "Admin", Salary = 51000 },
                new Employee { Id = 107, Name = "Gopi", Branch = "Hyd", Department = "Developer", Salary = 57000 },
                new Employee { Id = 108, Name = "Harini", Branch = "Chn", Department = "Admin", Salary = 49000 },
                new Employee { Id = 109, Name = "Isha", Branch = "Pune", Department = "Developer", Salary = 59000 },
                new Employee { Id = 110, Name = "Jaya", Branch = "Hyd", Department = "IT", Salary = 61000 },
                new Employee { Id = 111, Name = "Kiran", Branch = "Chn", Department = "Admin", Salary = 52000 },
                new Employee { Id = 112, Name = "Lalitha", Branch = "Pune", Department = "Developer", Salary = 48000 },
                new Employee { Id = 113, Name = "Mohan", Branch = "Hyd", Department = "IT", Salary = 60000 },
                new Employee { Id = 114, Name = "Neha", Branch = "Chn", Department = "Developer", Salary = 57000 },
                new Employee { Id = 115, Name = "Omkar", Branch = "Pune", Department = "Admin", Salary = 54000 },
                new Employee { Id = 116, Name = "Priya", Branch = "Hyd", Department = "Developer", Salary = 59000 },
                new Employee { Id = 117, Name = "Qadir", Branch = "Chn", Department = "IT", Salary = 61000 },
                new Employee { Id = 118, Name = "Rohit", Branch = "Pune", Department = "Developer", Salary = 58000 },
                new Employee { Id = 119, Name = "Sita", Branch = "Hyd", Department = "Admin", Salary = 47000 },
                new Employee { Id = 120, Name = "Teja", Branch = "Chn", Department = "IT", Salary = 60000 }
            };


            //----------------------------------------------------------------------------//
            // Filtering with Where Condition

            // Print the list of employees where the Branch == Hyd



            // Print the list of employees where Employee Name start with 'A'


            // Print the list of employees where Employee Name Ends with 'a'



            // Print the list of employees where Branch = "Hyd" and Department = "Developer"



            // Print the list of employees where Employee Name contains with 'ha'
            //hint : e.Name.IndexOf()



            // Print the list where the salary of employee is less than 50,000




            //-----------------------------------------------------------------------------------------------//
            //    Projection (Select)
            // Get all employees Name



            // Get All employees IDs and Names



            //-------------------------------------------------------------------------------------------------//
            // OrderBy
            // Print employees in descending order by ID


            //Print employees in ascending order by Salary


            //Print employees in Descending order by Salary



            //--------------------------------------------------------------------------------------------//
            // Grouping 

            //Group Employees by Branch and Count Them



            //Group Employees by Department and Calculate Average Salary


            //--------------------------------------------------------------------//
            // Distinct elements (Distinct)

            //Print Distinct Department



            //Print Distinct Branch



            //-----------------------------------------------//
            // Pagination (Skip, Take)

            //Skip first 10 and take next 10 and print the employee list



            // Print alternate employees and skip alternate 
            //ie: print employees with id = 101, 103, 105 ...
            // skip employees with id = 102, 104, 106...
            //use Take and Skip



            //----------------------------------------------------------------//
            //Joining collections (Join)

            //Department Heads
            var departments = new List<(string Department, string Head)>
                {
                    ("Admin", "Mr. Rao"),
                    ("Developer", "Ms. Devi"),
                    ("IT", "Mr. Kumar")
                };

            //print employee with their department head as Employee name | Department | Department Head
            
        }
    }
}

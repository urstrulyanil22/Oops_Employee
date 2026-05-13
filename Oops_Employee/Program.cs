using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Oops_Employee
{
  
        class Employee
        {
            int empId;
            string empName;
            double empSalary;
            string companyName;

        
            public void AcceptDetails()
            {
                Console.Write("Enter Employee ID: ");
                empId = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Employee Name: ");
                empName = Console.ReadLine();

                Console.Write("Enter Employee Salary: ");
                empSalary = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Company Name: ");
                companyName = Console.ReadLine();
            }

     
            public void DisplayDetails()
            {
                Console.WriteLine("\nEmployee ID      : " + empId);
                Console.WriteLine("Employee Name    : " + empName);
                Console.WriteLine("Employee Salary  : " + empSalary);
                Console.WriteLine("Company Name     : " + companyName);
                Console.WriteLine("----------------------------------");
            }
        }

        internal class Program
        {
            static void Main(string[] args)
            {
             
                Employee[] emp = new Employee[5];

             
                for (int i = 0; i < 5; i++)
                {
                    emp[i] = new Employee();

                    Console.WriteLine("\nEnter Details of Employee " + (i + 1));
                    emp[i].AcceptDetails();
                }

            
                Console.WriteLine("\n===== Employee Details =====");

                for (int i = 0; i < 5; i++)
                {
                    emp[i].DisplayDetails();
                }

                Console.ReadLine();
            }
        }
    }


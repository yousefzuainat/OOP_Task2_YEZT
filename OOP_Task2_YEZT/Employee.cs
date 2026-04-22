using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Task2_YEZT
{

    
       public abstract class Employee
        {
            public string Name { get; set; }
            public abstract double CalculateSalary();
        }

        public class FullTimeEmployee : Employee
        {
            public double Salary;

            public override double CalculateSalary()
            {
                return Salary;
            }
        }

        public class PartTimeEmployee : Employee
        {
            public double HourlyRate;
            public int Hours;

            public override double CalculateSalary()
            {
                return HourlyRate * Hours;
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                FullTimeEmployee e1 = new FullTimeEmployee();
                e1.Name = "Ali";
                e1.Salary = 1000;

                PartTimeEmployee e2 = new PartTimeEmployee();
                e2.Name = "Sara";
                e2.HourlyRate = 10;
                e2.Hours = 50;

                Console.WriteLine(e1.CalculateSalary());
                Console.WriteLine(e2.CalculateSalary());
            }
        }
    }

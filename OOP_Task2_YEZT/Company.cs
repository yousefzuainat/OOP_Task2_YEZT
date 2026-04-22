using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Task2_YEZT
{
    public  class Company
    {
        public static string companyName {  get; set; }

        public string[] employeeName = new string[] { };


        public void Print()
        {
            Console.WriteLine(companyName);

            foreach (var item in employeeName)
            {
                Console.Write($"{item} \t");
            }
        }


    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Task2_YEZT
{
    public class Calculator
    {
        public void Add(int x ,int y)
        {
            Console.WriteLine(x+y);
        }


        public void Add(double x ,double y) { Console.WriteLine(x+ y); }

        public void Add(decimal x ,decimal y) { Console.WriteLine(x+ y); }
    }
}

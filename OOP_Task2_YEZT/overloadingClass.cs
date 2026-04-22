using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Task2_YEZT
{
    public class overloadingClass
    {
        public void Add (int num , int num2)
        {
            Console.WriteLine(num + num2 );
        }

        public void Add (int num , int num2 ,int num3)
        {
            Console.WriteLine(num+num3+num2);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Task2_YEZT
{
    public class VisitorCounter
    {
        public static int num = 0;

        public VisitorCounter()
        {
            num++;
        }

        
        public static void printVistor()
        {
            Console.WriteLine(num);
        }
    }
}

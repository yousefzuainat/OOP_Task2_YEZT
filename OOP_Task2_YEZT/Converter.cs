using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Task2_YEZT
{
    public class Converter
    {

        public static void KilometersToMiles(int x)
        {
            Console.WriteLine(x * 0.621371);
        }

        public static void CelsiusToFahrenheit(int x)
        {
            Console.WriteLine((x * 9 / 5) + 32);
        }
    }
}

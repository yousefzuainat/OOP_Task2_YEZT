using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Task2_YEZT
{
    public class Animal
    {
        public virtual void Speek()
        {
            Console.WriteLine("Animal Speek");
        }
    }


    public class cat : Animal
    {

        public override void Speek()
        {
            Console.WriteLine("Cat speek");
        }
    }

}

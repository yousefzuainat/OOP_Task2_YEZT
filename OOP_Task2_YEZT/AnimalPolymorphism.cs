using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Task2_YEZT
{
    public class AnimalPolymorphism
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("Animal Make Sound");
        }
    }


    public class DogPolymorphism : AnimalPolymorphism
    {
        public override void MakeSound()
        {
            Console.WriteLine("Dog Make Sound");
        }
    }


    public class catPolymorphism : AnimalPolymorphism
    {
        public override void MakeSound()
        {
            Console.WriteLine("cat Make Sound");
        }
    }
}

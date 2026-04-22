using System;

namespace OOP_Task2_YEZT
{
    public abstract class Shape
    {
        public abstract double GetArea();
    }

    // Square
    public class Square : Shape
    {
        public double x { get; set; }

        public override double GetArea()
        {
            return x * x;
        }
    }

    public class Circle : Shape
    {
        public double x { get; set; }

        public override double GetArea()
        {
            return Math.PI * x * x;
        }
    }

    
}
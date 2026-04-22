using System;

namespace OOP_Task2_YEZT
{
    public abstract class Appliance
    {
        public string Brand { get; set; }

        public abstract void TurnOn();
        public abstract void TurnOff();
    }

    public class WashingMachine : Appliance
    {
        public override void TurnOn()
        {
            Console.WriteLine($"Washing Machine ({Brand}) is starting the wash cycle...");
        }

        public override void TurnOff()
        {
            Console.WriteLine($"Washing Machine ({Brand}) has stopped.");
        }
    }

    public class AirConditioner : Appliance
    {
        public override void TurnOn()
        {
            Console.WriteLine($"Air Conditioner ({Brand}) is now cooling...");
        }

        public override void TurnOff()
        {
            Console.WriteLine($"Air Conditioner ({Brand}) is turned off.");
        }
    }


}
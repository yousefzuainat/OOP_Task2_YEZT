using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Task2_YEZT
{
    public class program
    {

       public static void Main( string[] args)
        {
            int x = 5;
            MathUtilities.calculateTheSquare(x);

            int y = 25;


            MathUtilities.SquareRoot(y);

            //Task 2 

            Converter.KilometersToMiles(20);


            Converter.CelsiusToFahrenheit(10);

            //Task3 

            VisitorCounter visitorCounter = new VisitorCounter();

            VisitorCounter visitorCounter2 = new VisitorCounter();

            VisitorCounter.printVistor();

            //Task4

            Company company = new Company();

            Company.companyName = "ZuainatCompany";

            //company.employeeName[1] = "yousef";
            //company.employeeName[0] = "yousef2";

            company.employeeName = new string [] { "yousef " , " Ahmad " , "Emad"  , "Zuainat" }   ;

            company.Print();

            //Task – OOP Principles

            overloadingClass overloading = new overloadingClass();


            overloading.Add(1, 2);

            overloading.Add(1, 2, 3);


            //
            VisitorCounter yousef = new VisitorCounter();
            VisitorCounter mohmad = new VisitorCounter();


            //


            Animal an = new Animal();

            an.Speek();

            cat cat = new cat();
            cat.Speek();

            //Polymorphism 

            Calculator calculator = new Calculator();
            calculator.Add(1, 2);

            calculator.Add(45.2, 3.4232);

            ////Task 
            ///
            Appliance wm = new WashingMachine();
            wm.Brand = "LG";

            Appliance ac = new AirConditioner();
            ac.Brand = "Samsung";

            wm.TurnOn();
            wm.TurnOff();

            Console.WriteLine("------------");

            ac.TurnOn();
            ac.TurnOff();

            ///

        }

    }

    }


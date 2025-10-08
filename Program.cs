using System;
using static CarFeule.Vehicle;

namespace CarFeule
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UserInput();
        }

        static void UserInput()
        {
            Console.WriteLine("Välj ditt fordon:");
            Console.WriteLine("1 = Bil");
            Console.WriteLine("2 = Motorcykel");
            Console.Write("Ditt val: ");

            while (true)
            {
                string input = Console.ReadLine();

                if (input == "1")
                {
                    Vehicle myCar = new Car();
                    myCar.CalculateEfficiency();
                    
                }
                else if (input == "2")
                {
                    Vehicle myBike = new Bike();
                    myBike.CalculateEfficiency();
                    
                }
                else
                {
                    Console.WriteLine("Ogiltigt val! Försök igen:");
                    UserInput();
                }
            }
        }
    }
}

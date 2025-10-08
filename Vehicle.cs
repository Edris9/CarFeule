using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarFeule
{
    public class Vehicle
    {
        public virtual void CalculateEfficiency()
        {
            Console.WriteLine(" Beräknar effektivitet....");

        }


        public class Car : Vehicle
        {
            public override void CalculateEfficiency()
            {
                Console.WriteLine("Ange din motorstorlek (t.ex. 1,0 | 1,2 | 1,4 | 1,6 | 2,0):");
                string input = Console.ReadLine();
                input = input.Replace('.', ',');
                double engineSize = Convert.ToDouble(input);
                double fuelConsumption;
                if (engineSize == 1.0)
                    fuelConsumption = 4.0;
                else if (engineSize == 1.2)
                    fuelConsumption = 4.5;
                else if (engineSize == 1.4)
                    fuelConsumption = 5.0;
                else if (engineSize == 1.6)
                    fuelConsumption = 5.5;
                else if (engineSize == 2.0)
                    fuelConsumption = 6.5;
                else
                {
                    Console.WriteLine("Okänd motorstorlek!");
                    return;
                }

                double distance = (100 / fuelConsumption) * 10;
                Console.WriteLine($"Din {engineSize}-liters motor kör cirka {distance:F1} km på 10 liter bränsle.");
            


            }
        }
        public class Bike : Vehicle
        {
            public override void CalculateEfficiency()
            {
                Console.WriteLine("Ange din motorstorlek (t.ex. 125, 250, 500, 750, 1000):");
                string input = Console.ReadLine();
                input = input.Replace(',', '.');
                double engineSize = Convert.ToDouble(input);
                double fuelConsumption;
                if (engineSize == 125)
                    fuelConsumption = 3.0;
                else if (engineSize == 250)
                    fuelConsumption = 3.5;
                else if (engineSize == 500)
                    fuelConsumption = 4.0;
                else if (engineSize == 750)
                    fuelConsumption = 5.0;
                else if (engineSize == 1000)
                    fuelConsumption = 6.0;
                else
                {
                    Console.WriteLine("Okänd motorstorlek!");
                    return;
                }

                double distance = (100 / fuelConsumption) * 10;
                Console.WriteLine($"Din {engineSize}cc motorcykel kör cirka {distance:F1} km på 10 liter bränsle.");
            }
        }



    }
}

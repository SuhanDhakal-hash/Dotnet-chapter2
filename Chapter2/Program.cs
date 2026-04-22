using System;

namespace Chapter2
{
    class ForeachLoop
    {
        static void Main()

        {
            string[] cars = { "bmw", "volvo", "ford", "Toyota", "Tata" };

            for (int i = 0; i < cars.Length; i++)
            {
                Console.WriteLine(cars[i]);
            }
        }
    }
}
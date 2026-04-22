using System;

namespace Chapter2
{
    internal class ffor_loop
    {
        static void Main(string[] args)
        {
            string[] cars = { "bmw", "volvo", "ford","Toyota","Tata" };

            for (int i = 0; i < cars.Length; i++)
            {
                Console.WriteLine(cars[i]);
            }
        }
    }
}
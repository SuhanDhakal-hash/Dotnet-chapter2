using System;

namespace Chapter2
{
    class Function
    {
        static void Main()
        {
            
            double x = 9.8;
            double y = 11.2;

            
            double result = Sub(x, y);

            Console.WriteLine($"Subtraction result is: {result}");
            Console.ReadKey();
        }

    
        static double Sub(double a, double b)
        {
            
            double difference = a - b;
            return difference;
        }
    }
}
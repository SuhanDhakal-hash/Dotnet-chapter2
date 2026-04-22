using System;

namespace Chapter2
{
    class OutModifier
    {
        
        static void MultipleReturnMethod(out int number, out string message)
        {
            
            number = 10;
            message = "Hello from method with out"; 
        }

        static void Main()
        {
            int num;
            string msg;

            
            MultipleReturnMethod(out num, out msg);

            Console.WriteLine(msg);
            Console.WriteLine($"Number: {num}");

            
            Console.ReadKey();
        }
    }
}
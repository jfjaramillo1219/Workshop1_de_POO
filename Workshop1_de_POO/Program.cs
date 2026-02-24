using System;
using System.Collections.Generic; // Required to use List<T>

namespace Workshop1_de_POO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Testing Constructors
                var t1 = new Time();
                var t2 = new Time(14);
                var t3 = new Time(9, 34);
                var t4 = new Time(19, 45, 56);
                var t5 = new Time(23, 3, 45, 678);

                // Using a List to store and iterate through Time objects
                var times = new List<Time> { t1, t2, t3, t4, t5 };

                foreach (Time time in times)
                {
                    // Printing results to the Console
                    Console.WriteLine($"Time: {time}");
                    Console.WriteLine($"\tMilliseconds: {time.ToMilliseconds(),15:N0}");
                    Console.WriteLine($"\tSeconds     : {time.ToSeconds(),15:N0}");
                    Console.WriteLine($"\tMinutes     : {time.ToMinutes(),15:N0}");
                    Console.WriteLine($"\tAdd         : {time.Add(t3)}");
                    Console.WriteLine($"\tIs Other day: {time.IsOtherDay(t4)}");
                    Console.WriteLine();
                }

                // Error Handling Test: This line is designed to fail intentionally
                // to verify that our validation logic works correctly.
                var t6 = new Time(45, -7, 90, -87);
            }
            catch (Exception exception)
            {
                // Catching and displaying the error message
                Console.WriteLine($"Exception caught: {exception.Message}");
            }
        }
    }
}
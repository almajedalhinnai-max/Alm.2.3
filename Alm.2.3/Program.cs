using System;
namespace Session2Tasks
{
    class Task3
    {
        static void Main(string[] args)
        {
            // task 3: multiplication table
            Console.Write("Enter a number: ");
            int num = int.Parse(Console.ReadLine());

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(num + " x " + i + " = " + (num * i));
            }
        }
    }
}
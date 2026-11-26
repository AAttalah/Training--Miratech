using System;

namespace Method
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // method = performs a section of code, whenever it's called "invoked".
            // benefit = lets us reuse code w/o writing it multiple times.

            string name = "Bro";
            int age = 29;
            singHappyBirthday(name, age);
            Console.ReadKey();
        }

        static void singHappyBirthday(string name, int age)
        {
            Console.WriteLine("Happy Birthday to you!");
            Console.WriteLine("Happy Birthday to you!");
            Console.WriteLine("Happy Birthday to you!");
            Console.WriteLine("Hello, " + name + "! You are " + age + " years old.");
            Console.WriteLine("Happy Birthday to you!");
            Console.WriteLine("Happy Birthday to you!");
        }
    }
}

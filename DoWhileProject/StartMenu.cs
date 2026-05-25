using System;
using System.Collections.Generic;
using System.Text;

namespace DoWhileProject
{
    internal static class StartMenu
    {
        public static int PrintStartMenu()
        {
            Console.WriteLine("Main menu");
            Console.Write("Choose an option: ");
            Console.WriteLine("Type a number to go to the meanu");
            Console.WriteLine("1. Youth or Pension");
            Console.WriteLine("2. Group ticket price");
            Console.WriteLine("3. Repeat text ten times");
            Console.WriteLine("4. The third word");
            Console.WriteLine("0. Exit program");
            IConsoleReader consoleReader = new ConsoleReader(new InputProvider());
            int num = consoleReader.ReadZeroNumberFromConsole("Please type number between 0 and 4");
            switch (num)
            {
                case 0:
                    Console.WriteLine("You exsit from program");
                    Environment.Exit(0);
                    break;
                case 1:
                    Console.WriteLine("please type the age to get the cost ");
                    break;
                case 2:
                    Console.WriteLine("How many people");
                    break;
                case 3:
                    Console.WriteLine("Write a word to repate it 10 times");
                    break;
                case 4:
                    Console.WriteLine("Write a sentence with 3 words at least");
                    break;
                default:
                    Console.WriteLine("Invalid input. Please try again.");
                    break;
            }

            return num;
        }
    }
}

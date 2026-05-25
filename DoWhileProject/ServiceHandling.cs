using System;
using System.Collections.Generic;
using System.Text;

namespace DoWhileProject
{
    internal class ServiceHandling: IServiceHandling
    {
        private readonly IConsoleReader _input;

        public ServiceHandling(IConsoleReader input)
        {
            _input = input;
        }

        public decimal GetGroupCosts(int[] ages)
        {
            decimal result = default(decimal);
            foreach (int age in ages)
            {
                result += CheckCost(age);
            }

            return result;
        }

        public string GetTextTenTimes(string text)
        {
            string[] array = new string[10];
            for (int i = 0; i < 10; i++)
            {
                array[i] = text;
            }

            return string.Join(" ", array);
        }

        public string GetThiredWorld(string sentence)
        {
            if (sentence != null && sentence != string.Empty)
            {
                string[] array = sentence.Split(" ");
                if (array.Length >= 3)
                {
                    return array[2];
                }
            }

            return string.Empty;
        }

        public decimal CheckCost(int age)
        {
            if (age < 20)
            {
                return 80m;
            }

            if (age > 64)
            {
                return 90m;
            }

            return 120m;
        }

        public int[] GetGroupAges(int numberOfPeople)
        {
            int[] array = new int[numberOfPeople];
            for (int i = 0; i < numberOfPeople; i++)
            {
                int num = _input.ReadNumberFromConsole($"please enter the age for {i + 1} correctly ");
                if (num != 0 && i + 1 < numberOfPeople)
                {
                    Console.WriteLine("Add next... age");
                }

                array[i] = num;
            }

            return array;
        }
    }
}

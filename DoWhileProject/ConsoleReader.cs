
namespace DoWhileProject
{
    public class ConsoleReader : IConsoleReader
    {
        private readonly IInputProvider _input;

        public ConsoleReader(IInputProvider input)
        {
            _input = input;
        }

        public int ReadNumberFromConsole(string errorMessage)
        {
            int result;
            while (!int.TryParse(_input.ReadLine(), out result) || result <= 0 || result > 150)
            {
                Console.WriteLine(errorMessage);
            }

            return result;
        }

        public int ReadZeroNumberFromConsole(string errorMessage)
        {
            int result;
            while (!int.TryParse(_input.ReadLine(), out result) || result < 0 || result > 4)
            {
                Console.WriteLine(errorMessage);
            }

            return result;
        }
    }
}

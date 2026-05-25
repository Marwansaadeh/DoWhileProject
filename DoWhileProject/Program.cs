using DoWhileProject;

int choiceNumbers;

do
{
    IInputProvider inputProvider = new InputProvider();
    IConsoleReader consoleReader = new ConsoleReader(inputProvider);
    IServiceHandling serviceHandling = new ServiceHandling(consoleReader);
    choiceNumbers = StartMenu.PrintStartMenu();
    switch (choiceNumbers)
    {
        case 1:
            int age = consoleReader.ReadNumberFromConsole("please type a valid age more than 0 and less than 150");
            decimal cost = serviceHandling.CheckCost(age); Console.WriteLine($"the cost is {cost} kr");
            break;

        case 2:
            int numberOfpeople = consoleReader.ReadNumberFromConsole("please type a valid number");

            Console.WriteLine("Please add ages");
            int[] ages = serviceHandling.GetGroupAges(numberOfpeople);
            decimal totaleCost = serviceHandling.GetGroupCosts(ages);
            Console.WriteLine($"total cost of the group is {totaleCost} kr");
            break;


        case 3:
            bool isValed = true;
            string word = inputProvider.ReadLine();
            do
            {
                word = serviceHandling.GetTextTenTimes(word);
                if (word == string.Empty) { isValed = true; Console.WriteLine("Please type a sentence with at least 3 words"); }
                else { isValed = false; }
            }
            while (isValed);
            Console.WriteLine(word); break;

        case 4:
            string thirdWord;
            bool isValedInput = true;

            do
            {
                string sentence = inputProvider.ReadLine();
                thirdWord = serviceHandling.GetThiredWorld(sentence);
                if (thirdWord == string.Empty)
                {
                    isValedInput = true; Console.WriteLine("Please type a sentence with at least 3 words");
                }
                else
                {
                    isValedInput = false;
                }
            } while (isValedInput);

            Console.WriteLine(thirdWord); break;

        default:
            Console.WriteLine("Invalid input. Please try again.");
            break;
    }
} while (choiceNumbers != 0);
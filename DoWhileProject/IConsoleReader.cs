using System;
using System.Collections.Generic;
using System.Text;

namespace DoWhileProject
{
    public interface IConsoleReader
    {
        int ReadNumberFromConsole(string errorMessage);
        int ReadZeroNumberFromConsole(string errorMessage);
    }
}

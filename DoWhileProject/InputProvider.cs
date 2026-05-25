using System;
using System.Collections.Generic;
using System.Text;

namespace DoWhileProject
{
    internal class InputProvider : IInputProvider
    {
        public string ReadLine()
        {
            return Console.ReadLine();
        }
    }
}

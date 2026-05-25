using System;
using System.Collections.Generic;
using System.Text;

namespace DoWhileProject
{
    internal interface IServiceHandling
    {
        decimal CheckCost(int age);

        decimal GetGroupCosts(int[] ages);

        int[] GetGroupAges(int numberOfPeople);

        string GetTextTenTimes(string text);

        string GetThiredWorld(string stentence);
    }
}

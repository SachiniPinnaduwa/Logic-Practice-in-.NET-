using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicPractice.Problems
{
    internal class RiverseStringProblem
    {
        public string ReverseString(string input)
        {
            char[] chars = input.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }

        public void Run()
        {
            Console.WriteLine("Reverse string is = " + ReverseString("Sachini"));
        }
    }
}

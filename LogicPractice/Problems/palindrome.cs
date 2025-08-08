using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicPractice.Problems
{
    internal class palindrome
    {
        public bool IsPalindrome(string input)
        {
            string reversed = new string(input.Reverse().ToArray());
            return input.Equals(reversed, StringComparison.OrdinalIgnoreCase);
        }

        public void Run()
        {
            Console.WriteLine("Is palidrome? = " + IsPalindrome("Madam"));
        }
    }
}

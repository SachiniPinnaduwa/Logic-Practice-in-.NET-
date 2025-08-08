using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicPractice.Problems
{
    internal class FactorialProblem
    {
        public int Factorial(int n)
        {
            if (n <= 1) return 1;
            return n * Factorial(n - 1);
        }

        public void Run()
        {
            Console.WriteLine("Factorial of 5 = " + Factorial(5));
        }
    }
}

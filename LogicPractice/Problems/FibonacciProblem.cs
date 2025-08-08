using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicPractice.Problems
{
    internal class FibonacciProblem
    {
        public int Fibonacci(int n)
        {
            if (n <= 1) return n;
            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }

        public void Run()
        {
            Console.WriteLine("Fibonacci of 5 = " + Fibonacci(5));
        }
    }
}

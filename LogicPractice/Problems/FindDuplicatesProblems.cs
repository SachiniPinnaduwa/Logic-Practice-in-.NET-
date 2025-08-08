using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicPractice.Problems
{
    internal class FindDuplicatesProblems
    {
        public void FindDuplicates(int[] nums)
        {
            var seen = new HashSet<int>();
            var duplicates = new HashSet<int>();

            foreach (var num in nums)
            {
                if (!seen.Add(num))
                    duplicates.Add(num);
            }

            Console.WriteLine("Duplicates are: " + string.Join(", ", duplicates));
        }

        public void Run()
        {
            int[] numbers = new int[] { 1, 2, 3, 2, 4, 5, 1 };
            FindDuplicates(numbers); //
        }
    }
}

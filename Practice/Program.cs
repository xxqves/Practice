using System.Diagnostics.Metrics;

namespace Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string allowed = "ab";
            string[] words = { "ad", "bd", "aaab", "baa", "badab" };
            Console.WriteLine(CountConsistentStrings(allowed, words));
        }

        static int CountConsistentStrings(string allowed, string[] words)
        {
            int counter = 0;

            var allowedSet = new HashSet<char>(allowed);

            foreach (var word in words)
            {
                bool isConsistent = true;
                foreach (var ch in word)
                {
                    if (!allowedSet.Contains(ch))
                    {
                        isConsistent = false;
                        break;
                    }
                }
                if (isConsistent)
                {
                    counter++;
                }
            }

            return counter;
        }
    }
}
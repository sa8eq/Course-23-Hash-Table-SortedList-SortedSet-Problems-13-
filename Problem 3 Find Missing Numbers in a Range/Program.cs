using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


internal class Program
{
    static void Main(string[] args)
    {
        SortedSet<int> nums = new SortedSet<int>(new int[] { 1, 2, 3, 5, 6, 8, 9, 10 });
        for (int i = 1; i <= 10; i++)
        {
            if(!nums.Contains(i))
            {
                Console.WriteLine($"Missing Number In SortedSet Was Found: {i}");
            }    
        }
    }
}


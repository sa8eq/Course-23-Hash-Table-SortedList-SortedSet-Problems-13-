using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


internal class Program
{
    static void Main(string[] args)
    {
        List<int> nums = new List<int>(new int[] { 9, 5, 8, 7, 4, 5, 6, 6, 3, 1, 2, 3, 6, 5, 4, 8, 9, 7 });

        Console.WriteLine($"Unsorted And Duplicated Nums List Count Is: {nums.Count}");
        Console.WriteLine(string.Join(", ", nums));
        SortedSet<int> sortednums = new SortedSet<int>(nums);

        Console.WriteLine($"\nAfter Sorting And Removing Duplicates Count: {sortednums.Count}");
        Console.WriteLine(string.Join(", ", sortednums));
        
    }
}


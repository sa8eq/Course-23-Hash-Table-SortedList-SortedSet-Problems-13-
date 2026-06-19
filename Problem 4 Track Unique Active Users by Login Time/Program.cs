using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


internal class Program
{
    static void Main(string[] args)
    {
        SortedSet<DateTime> activeUsers = new SortedSet<DateTime>();

        activeUsers.Add(new DateTime(2026, 6, 18, 10, 15, 0));
        activeUsers.Add(new DateTime(2026, 6, 18, 11, 15, 0));
        activeUsers.Add(new DateTime(2026, 6, 18, 12, 15, 0));
        Console.WriteLine("Active users login times (sorted):");
        foreach (var time in activeUsers)
        {
            Console.WriteLine(time);
        }
    }
}


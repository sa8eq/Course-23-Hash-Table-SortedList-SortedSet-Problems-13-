using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


internal class Program
{
    static void Main(string[] args)
    {
        //SortedSet<DateTime> movietime = new SortedSet<DateTime>();

        //movietime.Add(new DateTime(2026, 6, 20, 18, 0, 0));
        //movietime.Add(new DateTime(2026, 6, 20, 20, 0, 0));
        //movietime.Add(new DateTime(2026, 6, 20, 22, 0, 0));

        //foreach(var i in movietime)
        //{
        //    Console.WriteLine($"Next Movie Time: {i}");
        //}


        SortedSet<DateTime> showtimes = new SortedSet<DateTime>
        {
            new DateTime(2024, 11, 19, 14, 0, 0),
            new DateTime(2024, 11, 19, 12, 30, 0),
            new DateTime(2024, 11, 19, 16, 15, 0)
        };

        Console.WriteLine("Next showtime: " + showtimes.Min);
        Console.WriteLine("All showtimes:");
        foreach (var time in showtimes)
        {
            Console.WriteLine(time.ToShortTimeString());
        }
    }
}


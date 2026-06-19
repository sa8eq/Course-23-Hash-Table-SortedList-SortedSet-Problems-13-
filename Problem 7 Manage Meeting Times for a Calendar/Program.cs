using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


internal class Program
{
    static void Main(string[] args)
    {
        SortedSet<DateTime> MeetingTimes = new SortedSet<DateTime>();

        MeetingTimes.Add(new DateTime(2026, 7, 1, 12, 30, 0));
        MeetingTimes.Add(new DateTime(2026, 7, 1, 14, 30, 0));
        MeetingTimes.Add(new DateTime(2026, 7, 1, 16, 30, 0));


        

        Console.WriteLine("First Meeting Is: ");
        Console.WriteLine(MeetingTimes.Min());
        Console.WriteLine("Meetings Of The Day:");
        foreach (var i in MeetingTimes)
        {
            Console.WriteLine(i);
        }
    }
}


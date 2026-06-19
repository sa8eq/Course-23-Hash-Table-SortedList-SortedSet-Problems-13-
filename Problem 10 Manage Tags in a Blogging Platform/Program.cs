using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


internal class Program
{
    static void Main(string[] args)
    {
        SortedSet<string> tags = new SortedSet<string>
        {
            "C#", "Programming", "Tutorial", "DotNet"
        };
        tags.Add("Coding");
        tags.Add("Programming"); 

        Console.WriteLine("All Tags:");
        foreach (var tag in tags)
        {
            Console.WriteLine(tag);
        }

    }
}


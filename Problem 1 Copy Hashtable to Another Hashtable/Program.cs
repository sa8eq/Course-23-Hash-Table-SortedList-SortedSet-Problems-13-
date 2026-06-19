using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


internal class Program
{
    static void Main(string[] args)
    {
        Hashtable Hash1 = new Hashtable();

        Hash1.Add("Sadeq", 1);
        Hash1.Add("Ahmed", 2);
        Hash1.Add("Omar", 3);

        Hashtable Hash2 = new Hashtable(Hash1);

        foreach(DictionaryEntry i in Hash2)
        {
            Console.WriteLine($"Key: {i.Key}, Value: {i.Value}");
        }
    }
}


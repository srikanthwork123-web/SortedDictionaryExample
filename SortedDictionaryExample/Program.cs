using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortedDictionaryExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //SortedDictionary ,if you insert the data into SortedDictionary  in unorderwise it willsort the data ascending order
            SortedDictionary<string, string> names = new SortedDictionary<string, string>();
            names.Add("1", "Name1");
            names.Add("4", "Name1");
            names.Add("5", "Name1");
            names.Add("3", "Name1");
            names.Add("2", "Name1");
            foreach (KeyValuePair<string, string> kv in names)
            {
                Console.WriteLine(kv.Key + " " + kv.Value);
            }

//ascending order it will sort the data.
            SortedDictionary<string, string> stringnames = new SortedDictionary<string, string>();
            stringnames.Add("z", "Name1");
            stringnames.Add("a", "Name1");
            stringnames.Add("x", "Name1");
            stringnames.Add("3", "Name1");
            stringnames.Add("b", "Name1");
            foreach (KeyValuePair<string, string> kv in stringnames)
            {
                Console.WriteLine(kv.Key + " " + kv.Value);
            }

            Console.ReadLine();
        }
    }
}

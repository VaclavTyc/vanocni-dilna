using System.Globalization;

namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Merry christmas!");
        List<string> _presents = new List<string>();
        LoadPresents(_presents);
        ReturnPresents(_presents);
        ReturnNumPresents(_presents);
    }
    static void LoadPresents(List<string> wishes)
    {
        string wish = "";
        do
        {
            Console.WriteLine("What do you wish for?");
            wish = Console.ReadLine();
            if(wish != "")
               wishes.Add(wish);
        } while (wish != "");
    }

    static void ReturnPresents(List<string> presents)
    {
        int number = 1;
        Console.WriteLine("List of presents:");
        foreach (string p in presents)
        {
            Console.WriteLine($"{number}. {p}{Environment.NewLine}");
            number++;
        }
    }

    static void ReturnNumPresents(List<string> presents)
    {
        int count = 0;
        foreach (string pr in presents)
        {
            count++;
        }
        Console.WriteLine($"Present count: {count}");
        Console.ReadKey();
    }
}
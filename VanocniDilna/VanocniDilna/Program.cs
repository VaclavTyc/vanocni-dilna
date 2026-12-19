using System.Globalization;

namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Merry christmas!");
        List<Present> _presents = new List<Present>();
        LoadPresents(_presents);
        ReturnPresents(_presents);
        ReturnNumPresents(_presents);
        Console.WriteLine("Press Enter to continue...");
        while (Console.ReadKey(true).Key != ConsoleKey.Enter)
        {}
        PaintChristmasTree();
    }
    static void LoadPresents(List<Present> wishes)
    {
        string wishName;
        double wishPrice;
        do
        {
            Console.WriteLine("What do you wish for?");
            wishName = Console.ReadLine().Trim().ToLower();
            if(wishName != "")
            {
                Console.WriteLine("What much it costs?");
                wishPrice = double.Parse(Console.ReadLine());
                Present wish = new Present(wishName, wishPrice);
                wishes.Add(wish);
            }
        } while (wishName != "");
    }

    static void ReturnPresents(List<Present> presents)
    {
        int number = 1;
        double priceCombined = 0;
        Console.WriteLine("List of presents:");
        foreach (Present p in presents)
        {
            Console.WriteLine($"{number}. {p}{Environment.NewLine}");
            number++;
            priceCombined += p.Price;
        }
        Console.WriteLine($"Price of all presents combined: {priceCombined}");
    }

    static void ReturnNumPresents(List<Present> presents)
    {
        int count = 0;
        foreach (Present pr in presents)
        {
            count++;
        }
        Console.WriteLine($"Present count: {count}");
    }
    
    static void PaintChristmasTree()
    {
        Console.Write("Enter height of the christmas tree:");
        int treeHeight = int.Parse(Console.ReadLine());
        if (treeHeight < 2)
        {
            Console.WriteLine("Tree height must be at least 2");
            return;
        }
        
        for (int i = 0; i < treeHeight; i++)
        {
            string spaces = new string(' ', treeHeight - i - 1);
            string stars = new string('*', 2 * i + 1);
            Console.WriteLine(spaces + stars);
        }
        
        for (int i = 0; i < treeHeight/3; i++)
        {
            string trunkSpaces = new string(' ', treeHeight - 1);
            Console.WriteLine(trunkSpaces + "|");
        }
    }
}
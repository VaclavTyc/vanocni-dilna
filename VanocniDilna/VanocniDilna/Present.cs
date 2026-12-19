namespace VanocniDilna;

public class Present
{
    public string Name { get; set; }
    public double Price { get; set; }

    public Present(string name, double price)
    {
        Name = name;
        Price = price;
    }

    public override string ToString()
    {
        return $"{Name} | {Price} Kc";
    }
}
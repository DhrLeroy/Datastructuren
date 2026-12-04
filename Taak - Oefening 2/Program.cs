using Taak___Oefening_2;

var producten = new List<Product>()
{
    new Product("Spaghetti", 22.5f),
    new Product("Water", 3.5f),
    new Product("Lasagne", 26f)
};


var tafels = new List<List<Product>>();

for(int i = 0; i < 14; i++)
{
    tafels.Add(new List<Product>());
}

while (true)
{
    Console.Write("Tafel: ");
    var tafelnummer = Convert.ToInt32(Console.ReadLine());
    Console.Write("Gerecht: ");
    var gerecht_naam = Console.ReadLine();
    if( gerecht_naam.Equals("rekening", StringComparison.CurrentCultureIgnoreCase))
    {
        Console.WriteLine($"Totaal: {tafels[tafelnummer-1].Sum(g => g.Prijs)} euro");
    }
    else
    {
        var gerecht = producten.First(p => p.Naam.Equals(gerecht_naam, StringComparison.CurrentCultureIgnoreCase));
        tafels[tafelnummer - 1].Add(gerecht);
    }
}
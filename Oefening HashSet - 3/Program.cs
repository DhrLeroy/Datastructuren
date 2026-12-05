var tickets_verkocht = new HashSet<string>() { "ABC123", "DEF456", "GHI789" };
var tickets_gescand = new HashSet<string>();
while (true)
{
    Console.Write("Barcode: ");
    var barcode = Console.ReadLine();
    if(tickets_gescand.Contains(barcode))
        Console.WriteLine("Dit ticket werd reeds gebruikt.");
    else
    {
        if(tickets_verkocht.Contains(barcode))
            Console.WriteLine("Welkom op ons evenement");
        else
            Console.WriteLine("Ongeldige barcode.");
    }
}
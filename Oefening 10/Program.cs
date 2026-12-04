var keuken = new Queue<string>();
var kassa = new Queue<string>();

var huidigeBestelling = "";

while (true)
{
    Console.Write("Actie: ");
    var actie = Console.ReadLine().ToUpper();
    if (actie == "B") {
        Console.Write("Naam: ");
        var naam = Console.ReadLine();

        Console.Write("Bestelling: ");
        var bestelling = Console.ReadLine();

        keuken.Enqueue($"{naam}: {bestelling}");
    }else if(actie == "F" && keuken.Count > 0)
    {
        huidigeBestelling = keuken.Dequeue();
        Console.WriteLine($"Keuken bereidt: {huidigeBestelling}");
    }else if(actie == "K" && huidigeBestelling != "")
    {
        kassa.Enqueue(huidigeBestelling);
        huidigeBestelling = "";
    }else if(actie == "V" && kassa.Count > 0)
    {
        Console.WriteLine($"Volgende klant: {kassa.Peek()}");
    }
    else if(actie == "D" && kassa.Count > 0)
    {
        Console.WriteLine($"{kassa.Dequeue()} werd opgehaald.");
    }
    else if(actie == "N" && kassa.Count > 0)
    {
        var klant = kassa.Dequeue();
        kassa.Enqueue(klant);

        Console.WriteLine($"{klant} opnieuw achteraan geplaatst.");
    }

}
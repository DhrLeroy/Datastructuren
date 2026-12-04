var boeken = new List<string>();

while (true)
{
    Console.Write("Boek: ");
    var boek = Console.ReadLine();
    if (boek.Equals("ingevuld", StringComparison.CurrentCultureIgnoreCase))
        break;
    boeken.Add(boek);
}

Console.Write("Welk boek werd er verkocht? ");
boeken.Remove(Console.ReadLine());
Console.WriteLine($"Overige boeken: {string.Join(", ", boeken)}");
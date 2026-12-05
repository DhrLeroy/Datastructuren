var spelers = new SortedSet<string>();

while (true)
{
    Console.Write("Speler toevoegen (t) of overzicht van alle spelers (o)? ");
    var keuze = Console.ReadLine().ToLower();

    if (keuze == "t")
    {
        Console.Write("Naam en voornaam: ");
        var speler = Console.ReadLine();
        var origineel = speler;

        while (spelers.Contains(speler))
        {
            Console.Write($"{speler} bestaat reeds. Geef een doopnaam extra op: ");
            var extraNaam = Console.ReadLine();

            speler = $"{origineel} {extraNaam}";
        }
        spelers.Add(speler);
    }
    else if (keuze == "o")
    {
        Console.WriteLine("Spelers:");
        foreach (string speler in spelers)
            Console.WriteLine(speler);
    }
}
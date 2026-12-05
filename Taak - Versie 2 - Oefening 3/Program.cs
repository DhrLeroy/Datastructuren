var vakken = new Dictionary<string, HashSet<string>>();

while (true)
{
    Console.Write("Wat wil je doen? ");
    var actie = Console.ReadLine();
    if (actie.Equals("t", StringComparison.CurrentCultureIgnoreCase))
    {
        Console.Write("Vak: ");
        var vak = Console.ReadLine();
        if (vakken.ContainsKey(vak))
            Console.WriteLine($"Vak {vak} bestaat al.");
        else
            vakken.Add(vak, new HashSet<string>());
    }
    else if (actie.Equals("v", StringComparison.CurrentCultureIgnoreCase))
    {
        Console.Write("Vak: ");
        var vak = Console.ReadLine();
        Console.Write("Voorkennis: ");
        var voorkennis = Console.ReadLine();
        vakken[vak].Add(voorkennis);
    }
    else if (actie.Equals("o", StringComparison.CurrentCultureIgnoreCase))
    {
        Console.Write("Vak: ");
        var vak = Console.ReadLine();
        var voorkennis = new HashSet<string>();
        foreach (var v in vakken[vak])
            voorkennis.Add(v);
        var count = -1;
        while (count != voorkennis.Count)
        {
            count = voorkennis.Count;
            foreach (var v1 in voorkennis.ToList())
            {
                foreach (var v2 in vakken[v1])
                {
                    voorkennis.Add(v2);
                }
            }
        }
        Console.WriteLine($"Verplichte voorkennis: {string.Join(", ", voorkennis)}");
    }
}
var boardingsgroepen = new List<string>() { "1", "2", "3" };

var passagiers = new Dictionary<string, Queue<string>>();
foreach(var boardinggroep in boardingsgroepen)
{
    passagiers[boardinggroep] = new Queue<string>();
}

while (true)
{
    Console.Write("Passagier: ");
    var passagier = Console.ReadLine();
    if (passagier.Equals("boarding", StringComparison.CurrentCultureIgnoreCase))
        break;
    Console.Write("Boardinggroep: ");
    var boardinggroep = Console.ReadLine();
    passagiers[boardinggroep].Enqueue(passagier);
}

foreach (var boardinggroep in boardingsgroepen)
{
    while (passagiers[boardinggroep].Count > 0)
        Console.WriteLine(passagiers[boardinggroep].Dequeue());
}
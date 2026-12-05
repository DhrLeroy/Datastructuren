var scores = new Dictionary<TimeSpan, string>();
var gebruikteTijden = new SortedSet<TimeSpan>();

for (int i = 0; i < 10; i++)
{
    Console.Write("Naam: ");
    var naam = Console.ReadLine();

    Console.Write("Tijd in seconden: ");
    var seconden = Convert.ToInt32(Console.ReadLine());

    TimeSpan tijd = TimeSpan.FromSeconds(seconden);

    while (gebruikteTijden.Contains(tijd))
    {
        tijd = tijd.Add(TimeSpan.FromMilliseconds(1));
    }

    gebruikteTijden.Add(tijd);

    scores.Add(tijd, naam);
}

Console.WriteLine();
Console.WriteLine("Top 3:");

var tijden = gebruikteTijden.ToList();

for(int i = 1; i <= 3; i++)
{
    var tijd = tijden[i - 1];
    Console.WriteLine($"{i}. {scores[tijd]} ({tijd})");
}
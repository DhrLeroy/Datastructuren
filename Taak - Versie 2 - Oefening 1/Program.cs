var badges = new HashSet<string>();

while (true)
{
    Console.Write("Badge: ");
    var badge = Console.ReadLine();
    var delen = badge.Split();
    var code = delen[0];
    var actie = delen[1];
    if (actie.Equals("(in)", StringComparison.CurrentCultureIgnoreCase))
        badges.Add(code);
    else if (actie.Equals("(uit)", StringComparison.CurrentCultureIgnoreCase))
        badges.Remove(code);
    else if(actie.Equals("(gestolen)", StringComparison.CurrentCultureIgnoreCase) && badges.Contains(code))
    {
        Console.WriteLine("De dief bevindt zich in het gebouw. Sluit uitgang af.");
    }
}
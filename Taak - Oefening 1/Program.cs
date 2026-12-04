var nummerplaten = new HashSet<string>();

while (true)
{
    var invoer = Console.ReadLine();
    var delen = invoer.Split(" ");
    var nummerplaat = delen[0].Trim().ToUpper();
    var actie = delen[1].Trim().ToLower();
    if(actie == "(in)")
        nummerplaten.Add(nummerplaat);
    else if(actie == "(uit)")
        nummerplaten.Remove(nummerplaat);
    else if(actie == "(signaal)" && nummerplaten.Contains(nummerplaat))
        Console.WriteLine($"{nummerplaat} in de tunnel. Sluit uitgang af.");
}
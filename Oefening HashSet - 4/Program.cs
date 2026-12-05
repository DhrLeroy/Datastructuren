var toegelaten_tekens = "azertyuioopqsdfghjklmwxcvbn .".ToHashSet();

Console.Write("Tekst: ");
var tekst = Console.ReadLine();

var fouten = false;
foreach(var c in tekst)
{
    if (!toegelaten_tekens.Contains(c))
    {
        Console.WriteLine($"{c} is niet toegestaan.");
        fouten = true;
        break;
    }
}
if(!fouten)
    Console.WriteLine("Geen fouten gevonden.");
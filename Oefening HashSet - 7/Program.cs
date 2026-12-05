Console.Write("Getal: ");
var getal = Convert.ToInt32(Console.ReadLine());

var priemfactoren = new HashSet<int>();

var deler = 2;

while (getal > 1)
{
    if (getal % deler == 0)
    {
        priemfactoren.Add(deler);
        getal /= deler;
    }
    else
    {
        deler++;
    }
}

Console.Write($"Priemfactoren: {string.Join(", ", priemfactoren)}");
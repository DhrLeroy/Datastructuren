var spelers = new List<string>();
var zetten = new Stack<string>();

Console.Write("Aantal spelers: ");
var aantal_spelers = Convert.ToInt32(Console.ReadLine());

for(int i = 1; i <= aantal_spelers; i++)
{
    Console.Write($"Speler {i}: ");
    spelers.Add(Console.ReadLine());
}

var speler_index = 0;
while (true)
{
    if (speler_index == aantal_spelers)
        speler_index = 0;

    var speler = spelers[speler_index];

    Console.Write($"{speler}: ");
    var zet = Console.ReadLine();
    if (zet == "<")
    {
        speler_index--;
        if (speler_index == -1)
            speler_index = aantal_spelers - 1;
        speler = spelers[speler_index];
        Console.Write($"{speler} ({zetten.Pop()}) was niet geldig): ");
        zet = Console.ReadLine();
    }
    zetten.Push(zet);
    speler_index++;
}
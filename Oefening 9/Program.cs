var route = new Stack<string>();

Console.Write("Straat: ");
route.Push(Console.ReadLine());

while (true)
{
    Console.Write("Kruispunt met: ");
    string straat = Console.ReadLine();

    if (straat == "Spreek iemand aan")
        break;

    route.Push(straat);
}

var terug = new Queue<string>();
var vorige = "";
while (route.Count > 1)
{
    var huidige = route.Pop();
    terug.Enqueue(huidige);

    if ((huidige.Equals("zessenstraat", StringComparison.CurrentCultureIgnoreCase) && vorige.Equals("zevenenstraat", StringComparison.CurrentCultureIgnoreCase))
        || (vorige.Equals("zessenstraat", StringComparison.CurrentCultureIgnoreCase) && huidige.Equals("zevenenstraat", StringComparison.CurrentCultureIgnoreCase)))
        break;
    vorige = huidige;
}

Console.Write($"Ga terug via {string.Join(" naar de ", terug)}");

Console.WriteLine(". Je bent er op 100 meter vandaan.");
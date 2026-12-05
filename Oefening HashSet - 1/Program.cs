var getallen = new HashSet<int>();

while (true)
{
    Console.Write("Getal: ");
    var invoer = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(invoer))
        break;
    getallen.Add(Convert.ToInt32(invoer));
}

getallen.RemoveWhere(g => g % 2 == 0);
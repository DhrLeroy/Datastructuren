var producten = new Stack<DateOnly>();

while (true)
{
    Console.Write("Vervaldatum: ");
    var vervaldatum = Console.ReadLine();
    if (vervaldatum.Equals("aangevuld", StringComparison.CurrentCultureIgnoreCase))
        break;
    producten.Push(DateOnly.Parse(vervaldatum));
}
Console.ReadLine();
Console.WriteLine($"Dit product vervalt op {producten.Pop()}");
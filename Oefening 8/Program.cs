var wachtlijst = new Queue<string>();

while (true)
{
    Console.Write("Naam: ");
    var naam = Console.ReadLine();
    if (naam.Equals("open", StringComparison.CurrentCultureIgnoreCase))
        break;
    wachtlijst.Enqueue(naam);
}

while (wachtlijst.Count > 0)
{
    Console.WriteLine($"{wachtlijst.Dequeue()} mag instappen");
}
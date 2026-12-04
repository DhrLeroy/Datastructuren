var afgeven = new Queue<string>();

while (true)
{
    Console.Write("Leerling: ");
    var leerling = Console.ReadLine();
    if (leerling.Equals("11u10", StringComparison.CurrentCultureIgnoreCase))
        break;
    afgeven.Enqueue(leerling);
}

while (afgeven.Count > 0)
{
    Console.ReadLine();
    Console.WriteLine($"{afgeven.Dequeue()} mag afgeven");
}
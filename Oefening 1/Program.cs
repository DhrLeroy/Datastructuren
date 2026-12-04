var studieplanning = new Queue<string>();

while (true)
{
    Console.Write("Taak: ");
    var taak = Console.ReadLine();
    if (taak.Equals("stop", StringComparison.CurrentCultureIgnoreCase))
        break;
    studieplanning.Enqueue(taak);
}

while(studieplanning.Count > 0)
{
    Console.ReadLine();
    Console.WriteLine(studieplanning.Dequeue());
}
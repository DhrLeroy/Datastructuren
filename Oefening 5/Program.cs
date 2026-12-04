var studieplanning = new Queue<string>();

while (true)
{
    Console.Write("Wat wil je doen (studeren / plannen)? ");
    var keuze = Console.ReadLine();
    if(keuze.Equals("plannen", StringComparison.CurrentCultureIgnoreCase))
    {
        Console.Write("Studieblok: ");
        var studieblok = Console.ReadLine();
        studieplanning.Enqueue(studieblok);
    }else if(keuze.Equals("studeren", StringComparison.CurrentCultureIgnoreCase))
        Console.WriteLine($"Studeer nu {studieplanning.Dequeue()}");
}
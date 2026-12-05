var boeken = new Stack<string>();

boeken.Push("Boek A");
boeken.Push("Boek B");
boeken.Push("Boek C");
boeken.Push("Boek D");
boeken.Push("Boek E");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("Boeken:");

    foreach (var boek in boeken)
    {
        Console.WriteLine(boek);
    }

    Console.Write("Welk boek wil je? ");
    var gezochtBoek = Console.ReadLine();

    var tijdelijk = new Queue<string>();
    bool gevonden = false;

    while (boeken.Count > 0)
    {
        string boek = boeken.Pop();

        if (boek == gezochtBoek)
        {
            gevonden = true;
            break;
        }

        tijdelijk.Enqueue(boek);
    }

    while (tijdelijk.Count > 0)
        boeken.Push(tijdelijk.Dequeue());

    if (gevonden)
    {
        Console.WriteLine($"{gezochtBoek} werd uit de boekenstapel gehaald.");
    }
    else
    {
        Console.WriteLine($"{gezochtBoek} werd niet gevonden.");
    }

    Console.WriteLine();
}
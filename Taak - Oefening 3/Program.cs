var programmas = new Dictionary<string, HashSet<string>>();

while (true)
{
    var actie = Console.ReadLine();
    Console.Write("Programma: ");
    var programma = Console.ReadLine();
    if (actie.Equals("r", StringComparison.CurrentCultureIgnoreCase))
    {
        if(programmas.ContainsKey(programma))
            Console.WriteLine($"Programma {programma} bestaat al.");
        else
            programmas.Add(programma, new HashSet<string>());
    }
    else if(actie.Equals("d", StringComparison.CurrentCultureIgnoreCase))
    {
        Console.Write("Dependency: ");
        var dependency = Console.ReadLine();
        programmas[programma].Add(dependency);
    }
    else if(actie.Equals("i", StringComparison.CurrentCultureIgnoreCase))
    {
        var dependencies = new HashSet<string>();
        foreach(var d in programmas[programma])
            dependencies.Add(d);
        var count = -1;
        while(count != dependencies.Count)
        {
            count = dependencies.Count;
            foreach(var program in dependencies.ToList())
            {
                foreach(var dependency in programmas[program])
                {
                    dependencies.Add(dependency);
                }
            }
        }
        Console.WriteLine($"Je hebt de volgende dependencies nodig: {string.Join(", ", dependencies)}");
    }
}
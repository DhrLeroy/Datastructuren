var terug = new Stack<string>();
var vooruit = new Stack<string>();
var startpagina = "Startpagina";
var huidigePagina = startpagina;
Console.WriteLine(huidigePagina);

while (true)
{
    Console.Write("Website: ");
    var invoer = Console.ReadLine();

    if (invoer == "<")
    {
        if (terug.Count == 0)
        {
            Console.WriteLine("Je kan niet terug gaan.");
        }
        else
        {
            vooruit.Push(huidigePagina);
            huidigePagina = terug.Pop();
            if(huidigePagina == startpagina)
                Console.WriteLine(startpagina);
            else
                Console.WriteLine($"Je bent op {huidigePagina}");
        }
    }
    else if (invoer == ">")
    {
        if (vooruit.Count == 0)
        {
            Console.WriteLine("Je kan niet naar een volgende pagina gaan.");
        }
        else
        {
            terug.Push(huidigePagina);
            huidigePagina = vooruit.Pop();

            Console.WriteLine($"Je bent op {huidigePagina}");
        }
    }
    else
    {
        terug.Push(huidigePagina);
        huidigePagina = invoer;

        vooruit.Clear();
    }
}
var stack = new Stack<string>();

while (true)
{
    Console.Write("Website: ");
    var website = Console.ReadLine();
    if (website.Equals("stop", StringComparison.CurrentCultureIgnoreCase))
        break;
    stack.Push(website);
}
Console.Read();
while (stack.Count > 0)
{
    Console.WriteLine($"Ga terug naar {stack.Pop()}");
    Console.Read();
}
Console.WriteLine("Startpagina");
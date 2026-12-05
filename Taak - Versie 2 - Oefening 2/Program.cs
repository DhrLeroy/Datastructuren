var pakjes = new Stack<string>();

for (int i = 1; i <= 10; i++)
{
    Console.Write($"Pakje {i}: ");
    pakjes.Push(Console.ReadLine());
}

Console.WriteLine();
Console.WriteLine($"Begin bij {pakjes.Pop()}.");
Console.ReadLine();

while (pakjes.Count > 0)
{
    Console.WriteLine($"Ga nu naar {pakjes.Pop()}.");
    Console.ReadLine();
}

Console.WriteLine("Ga om nieuwe pakjes!");
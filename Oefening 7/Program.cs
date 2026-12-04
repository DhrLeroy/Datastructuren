var playlist = new List<string>();

while (true)
{
    Console.Write("Liedje: ");
    var liedje = Console.ReadLine();
    if (liedje.Equals("klaar", StringComparison.CurrentCultureIgnoreCase))
        break;
    playlist.Add(liedje);
}
while (true)
{
    Console.Write("Welk liedje verwijderen? ");
    var liedje = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(liedje))
        break;
    playlist.Remove(liedje);
}
Console.WriteLine($"Het feestje begit met \"{playlist[0]}\" en eindigt met \"{playlist[playlist.Count-1]}\".");
for(int i = 1; i <= playlist.Count; i++)
    Console.WriteLine($"{i}. {playlist[i-1]}");
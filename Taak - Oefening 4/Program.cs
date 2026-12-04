var haakjes = new Stack<char>();

Console.Write("Berekening: ");
var berekening = Console.ReadLine();

foreach(var teken in berekening)
{
    if (teken == '(')
        haakjes.Push(teken);
    else if (teken == ')')
    {
        if(haakjes.Count > 0)
            haakjes.Pop();
        else
        {
            Console.WriteLine(") werd niet afgesloten!");
            break;
        }
    }
}
if(haakjes.Count > 0)
    Console.WriteLine("( werd niet afgesloten!");
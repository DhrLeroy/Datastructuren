Console.Write("Molecule: ");
var molecule = Console.ReadLine();

var atomen = new HashSet<string>();

var atoom = "";

var cijfers = "0123456789".ToHashSet();

var correct = true;

var teller = 0;
foreach(var c in molecule)
{
    if((teller == molecule.Length-1 || cijfers.Contains(c)))
    {
        if (teller == molecule.Length - 1)
            atoom += c;
        if (atomen.Contains(atoom))
        {
            correct = false;
            Console.WriteLine($"Niet correct. Atoom '{atoom}' komt meerdere keren voor.");
        }
        atomen.Add(atoom);
        atoom = "";
    }
    else
    {
        atoom += c;
    }
    teller++;
}
Console.Write("Html-content: ");
var html = Console.ReadLine();

var tags = new Stack<string>();

int positie = 0;
bool geldig = true;

while (positie < html.Length)
{
    if (html[positie] == '<')
    {
        int einde = html.IndexOf('>', positie);

        if (einde == -1)
        {
            Console.WriteLine("Tag werd niet afgesloten.");
            geldig = false;
            break;
        }

        var tag = html.Substring(positie + 1, einde - positie - 1);

        if (tag.EndsWith("/"))
        {
        }
        else if (tag.StartsWith("/"))
        {
            var tagNaam = tag.Substring(1);

            if (tags.Count == 0)
            {
                Console.WriteLine($"Onverwachte sluitende tag </{tagNaam}>");
                geldig = false;
                break;
            }

            var laatsteOpenTag = tags.Pop();

            if (laatsteOpenTag != tagNaam)
            {
                Console.WriteLine($"<{laatsteOpenTag}> werd niet correct afgesloten.");
                geldig = false;
                break;
            }
        }
        else
        {
            var tagNaam = "";

            var spatie = tag.IndexOf(' ');

            if (spatie >= 0)
            {
                tagNaam = tag.Substring(0, spatie);
            }
            else
            {
                tagNaam = tag;
            }

            tags.Push(tagNaam);
        }
        positie = einde;
    }
    positie++;
}

if (geldig)
{
    if (tags.Count > 0)
    {
        Console.WriteLine($"<{tags.Peek()}> werd niet correct afgesloten.");
    }
    else
    {
        Console.WriteLine("HTML is geldig.");
    }
}
















/*Console.Write("Html-content: ");
var html = Console.ReadLine();

var tags = new Stack<string>();

var geldig = true;
var current_tag = "";
var building_tag = false;
var closing = false;
foreach(var c in html)
{
    if (c == '<')
        building_tag = true;
    else if (c == '/')
    {
        closing = true;
        continue;
    }
    else if (closing && c == '>')
    {
        tags.Push(current_tag);
        building_tag = false;
    }
    else
    {
        current_tag += c;
    }
    closing = false;
}

if (geldig && tags.Count > 0)
{
    Console.WriteLine($"<{tags.Peek()}>-tag werd niet correct afgesloten");
}
else if (geldig)
{
    Console.WriteLine("HTML is geldig");
}*/
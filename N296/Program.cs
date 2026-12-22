using System.Net.WebSockets;

Console.WriteLine("Start");
using HttpClient c = new HttpClient();
Console.WriteLine("Henter HTML");
string html = await c.GetStringAsync("https://www.cadamsen.dk/kickoff");
Console.WriteLine($"HTML hentet - {html.Length} tegn");
Console.WriteLine(html.Count(i => i == 'C'));

Console.WriteLine(html.StartsWith("Claus"));

Task t1 = GemAsync("fil1.html", html);
Task t2 = GemAsync("fil2.html", html);
Task t3 = GemAsync("fil3.html", html);
Task t4 = Take1sek();
Task t5 = Take2sek();
Task t6 = Take1msek("Test1");
Task t7= Take1msek("Test2");
Task t8 = Take1msek("Test3");
await Task.WhenAll(t1, t2, t3, t4, t5, t6, t7, t8);
Console.WriteLine("Slut");

static async Task GemAsync(string filnavn, string tekst)
{
    await File.AppendAllTextAsync(filnavn, tekst);
    Console.WriteLine($"Gemt {filnavn}");
}

static async Task Take1msek(string test)
{
    Console.WriteLine($"1 millisekund er gået - {test}  ");
}


static async Task Take1sek()
{
    await Task.Delay(1000);
    Console.WriteLine("1 sekund er gået");
}

static async Task Take2sek()
{
    await Task.Delay(2000);
    Console.WriteLine("2 sekunder er gået");
}
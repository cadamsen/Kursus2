
using System.Net.WebSockets;

string url = "https://www.random.org/integers/?num=1&min=1&max=6&col=1&base=10&format=plain&rnd=new";

using HttpClient client = new HttpClient();
client.DefaultRequestHeaders.Add("User-Agent", "Chrome");

Console.WriteLine("Henter tal");
Task<string> t1 = client.GetStringAsync(url);
string tal = await t1;
Console.WriteLine($"Fik tallet: {tal}");

await System.IO.File.WriteAllTextAsync("tal.txt", tal);
Console.WriteLine("Tallet er gemt i tal.txt");

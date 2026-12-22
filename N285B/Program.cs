using System.Security.Cryptography.X509Certificates;

List<int> a = new List<int>() { 5, 1, 51, 7, 1, 56, 36, 5 };

Predicate<int> b = findVærdi;
b += findVærdi2;

Action<int> c = Skriv;


bool findVærdi(int x)
{
    if (x == 56)
    {
        Console.WriteLine("Findes");
    }
    else
    {
        Console.WriteLine("Findes ikke {x}");
    }
    return x == 56;
}

bool findVærdi2(int x)
{
    if (x == 36)
    {
        Console.WriteLine("Findes");
    }
    else
    {
        Console.WriteLine("Findes ikke");
    }
    return x == 36;
}

void Skriv(int tal)
{
    Console.WriteLine(tal);
}



Console.WriteLine(a.FindIndex(b));

Console.WriteLine("......................");

a.ForEach(c);   // ForEach tager en delegate som parameter. Skriv er en metode der matcher delegaten Action<int>.





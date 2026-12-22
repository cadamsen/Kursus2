List<int> a = new List<int>() { 5, 1, 56, 7, 1, 56, 36, 5 };

int index = a.FindIndex(Er56);
Console.WriteLine(index);

Console.WriteLine("......................");


foreach (var item in a) { 
    Skriv(item);
}

Console.WriteLine("......................");

a.ForEach(Skriv);   // ForEach tager en delegate som parameter. Skriv er en metode der matcher delegaten Action<int>.

a.FindAll(Er56).ForEach(Skriv);  // FindAll tager en delegate som parameter. Er56 er en metode der matcher delegaten Predicate<int>.

bool Er56(int x)
{
    return x == 56;
}


void Skriv(int tal)
{
    Console.WriteLine(tal);
}



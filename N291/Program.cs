using Dumpify;

int[] a = { 1, 5, 7, 2, 6, 7, 3, 5, 7, 8, 2, 5, 4, 1 };


a.Count().Dump();

a.Count(x => x == 7).Dump();

a.Sum().Dump();
a.Average().Dump();

a.OrderBy(x => x).Dump();

a.Where(x => x > 5).OrderBy(x => x).Dump();

a.Take(5).Dump();

a.Skip(5).Take(5).Dump();

Console.WriteLine(string.Join(", ", a.Skip(5).Take(5)));

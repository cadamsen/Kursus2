using Dumpify;

List<int> tal = new List<int> { 5, 5, 7, 3 };
List<int> res = FindUnikkeTal(tal, 5);  // 2, 3, 5

IEnumerable<int> res1 = tal.Where(x => x <= 5);
res1.Dump();
tal.Add(1);
res1.Dump();


//tal.Dump();
//res.Dump();

static List<int> FindUnikkeTal(List<int> tal, int max)
{
    List<int> tmp = new List<int>();
    for (int i = 0; i < tal.Count; i++)
    {
        if (tal[i] <= max && !tmp.Contains(tal[i]))
            tmp.Add(tal[i]);
    }
    tmp.Sort();
    return tmp;
}
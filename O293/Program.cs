using Dumpify;

Bæger bæger;

bæger = new Bæger(1, 1, 1, 1, 1);
bæger.Dump();

bæger = new Bæger(1, 1, 1, 2, 2);
bæger.Dump();

//Console.WriteLine($"Skriv værdien af et par {b.Par()}");

public class Bæger
{
    private Terning[] terninger = new Terning[5];

    public Bæger(Terning[] terninger)
    {
        if (terninger.Length != 5)
            throw new ArgumentException("Der skal være 5 terninger i bægeret");
        this.terninger = terninger;
    }

        public Bæger(params int[] værdier)
    {
        if (værdier.Length != 5)
            throw new ArgumentException("Der skal være 5 terninger i bægeret");
        for (int i = 0; i < 5; i++)
            terninger[i] = new Terning(værdier[i]);
    }

    public void Ryst()
    {
        for (int i = 0; i < 5; i++)
            terninger[i].Ryst();
    }

    public string Indhold
    {
        get
        {
            return string.Join(" ", terninger.Select(t => t.ToString()));
        }
    }


        //terninger.GroupBy(t => t.værdi).ToList().ForEach(g => Console.WriteLine($"Der er {g.Count()} {g.Key}'ere"));

        //terninger.GroupBy(t => t.værdi).ToList().ForEach(g => Console.WriteLine($"Der er {g.Count()} {g.Key}'ere = {g.Sum(t => t.værdi)}"));

        //Console.WriteLine($"Summen af alle terningernes værdier er {terninger.Sum(t => t.værdi)}");


    public int AntalEns(int værdi)
    {
        return terninger.Count(t => t.Værdi == værdi);
    }

    public int Sum(int værdi)
    {
        return terninger.Where(t => t.Værdi == værdi).Sum(t => t.Værdi);
    }

    public int SamletSum
    {
        get
        {
            return terninger.Sum(t => t.Værdi);
        }
    }


    public int Par  
    {
        get
        { 
            var par  = terninger.GroupBy(t => t.Værdi).Where(g => g.Count() >= 2).OrderByDescending(g => g.Key).FirstOrDefault();

            return par != null ? par.Key * 2 : 0;
        }
    }

    public int ToPar
    {
        get
        {
            var par = terninger.GroupBy(t => t.Værdi)
                            .Where(g => g.Count() >= 2)
                            .OrderByDescending(g => g.Key)
                            .Take(2)
                            .ToArray();
            return par.Length == 2 ? par[0].Key * 2 + par[1].Key * 2 : 0;
        }
    }

}

public class Terning
{
    public int Værdi { get; private set; }

    public Terning()
    {
        Ryst();
    }

    public Terning(int værdi)
    {
        this.Værdi = værdi;
    }

    public override string ToString()
    {
        return "[ " + this.Værdi + " ]";
    }

    public void Ryst()
    {
        this.Værdi = Random.Shared.Next(1, 7);
    }
}
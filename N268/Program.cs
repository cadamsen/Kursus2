
Terning t = new Terning();

t.ErRystet += (værdi, date) => Console.WriteLine($"Terningen er rystet til {værdi} : {date}" );
t.ErEnSekser += () => Console.WriteLine("Terningen er rystet til en sekser");
t.ToSekserITræk += () => Console.WriteLine("Terningen er rystet til to seksere i træk!!!!!!!!!!!!!!!");

// Test terningen
for (int i = 0; i < 100; i++)
{
    t.Ryst();
    t.Skriv();
}


class Terning
{
    public int Værdi { get; private set; }
    public event Action<int, DateTime> ErRystet;
       
    public event Action ErEnSekser;
    public event Action ToSekserITræk;

    public void Ryst()
    {
        int sidsteVærdi = Værdi;
        Værdi = Random.Shared.Next(1, 7);
        ErRystet?.Invoke(Værdi, DateTime.Now);
        if (Værdi == 6)
        {
            ErEnSekser?.Invoke();
        }
        if (sidsteVærdi == 6 && Værdi == 6)
        {
            ToSekserITræk?.Invoke();
        }
    }

    public void Skriv()
    {
        Console.WriteLine($"[ {this.Værdi} ]");
    }

    public Terning()
    {
        Ryst();
    }
}
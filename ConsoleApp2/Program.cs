
Terning terning = new Terning();

terning.Ryst();



public class Terning
{
    public int Værdi { get; private set; }
    private Random rnd = new Random();
    public void Ryst()
    {
        this.Værdi = rnd.Next(1, 7);
        this.Log($"Rystet til en {this.Værdi}'er");
    }

    private void Log(string tekst)
    {
        Console.WriteLine(tekst);
    }
    public Terning()
    {
        this.Ryst();
    }
}
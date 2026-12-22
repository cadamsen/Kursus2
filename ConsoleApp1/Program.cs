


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



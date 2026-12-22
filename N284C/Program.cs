Maskine m = new Maskine();
m.Log += tekst => Console.WriteLine(tekst);

m.Log += tekst => System.IO.File.AppendAllText(@"c:\temp\log.txt", tekst + Environment.NewLine);
m.Start();
m.Kør();
m.Stop();


/*void FilLog(string tekst)
{
    System.IO.File.AppendAllText(@"c:\temp\log.txt", tekst + Environment.NewLine);
}

*/

public class Maskine
{

    public Action<string> Log;


    public void Start()
    {
        Log?.Invoke(DateTime.Now.ToString("HH:mm:ss") + " Starter");
    }

    public void Stop()
    {
        Log?.Invoke(DateTime.Now.ToString("HH:mm:ss") + " Stopper");
    }

    public void Kør()
    {
        Log?.Invoke(DateTime.Now.ToString("HH:mm:ss") + " Kører");
    }
}
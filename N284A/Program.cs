Maskine m = new Maskine();
m.Log += ConsoleLog;
m.Log += FilLog; 
m.Log += ConsoleLogStorebokstaver;
m.StateChanged += getState;
m.Start();
m.Kør();
m.Stop();



void getState(bool running)
{
    if (running)
    {
        Console.WriteLine("Maskinen kører");
    }
    else
    {
        Console.WriteLine("Maskinen er stoppet");
    }
}

void ConsoleLog(string tekst)
{
    Console.WriteLine(tekst);
}

void FilLog(string tekst)
{
    System.IO.File.AppendAllText(@"c:\temp\log.txt", tekst + Environment.NewLine);
}

void ConsoleLogStorebokstaver(string tekst)
{
    Console.WriteLine(tekst.ToUpper());
}


public delegate void StateDelegateBool(bool running);


public delegate void LogDelegateString(string tekst);

public class Maskine
{

    public LogDelegateString Log;
    public StateDelegateBool StateChanged;

    public void Start()
    {
        Log?.Invoke(DateTime.Now.ToString("HH:mm:ss") + " Starter");
        StateChanged?.Invoke(true);
    }

    public void Stop()
    {
        Log?.Invoke(DateTime.Now.ToString("HH:mm:ss") + " Stopper");
        StateChanged?.Invoke(false);    
    }

    public void Kør()
    {
        Log?.Invoke(DateTime.Now.ToString("HH:mm:ss") + " Kører");
    }
}
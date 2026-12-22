using System.Timers;

System.Timers.Timer timer = new System.Timers.Timer(1000); // Timer sat til at udløbe hvert sekund (1000 ms)
timer.Elapsed += OnTimedEvent;
timer.Elapsed += DetteSkalOgsaaSke;

timer.AutoReset = true;
timer.Enabled = true;

Console.WriteLine("Timer startet. Tryk 'Enter' for at stoppe.");
Console.ReadLine();

static void OnTimedEvent(Object source, ElapsedEventArgs e)
{
    Console.WriteLine("Nuværende tid: " + DateTime.Now.ToString("HH:mm:ss"));
}

static void DetteSkalOgsaaSke(object source, ElapsedEventArgs e)
{
    Console.WriteLine("Test Test");
}
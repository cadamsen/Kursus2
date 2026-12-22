System.IO.FileSystemWatcher w = new System.IO.FileSystemWatcher(@"c:\temp", "*.txt");
w.EnableRaisingEvents = true;
w.Created += FileCreated;
w.Renamed += FileRenamed;
w.Changed += FileChanged;
Console.WriteLine("Lytter efter nye filer i c:\\temp");

// Kan også være en lambda
// w.Created += (s, e) => Console.WriteLine("Oprettet " + e.FullPath); 

Console.ReadLine();


void FileCreated(object sender, System.IO.FileSystemEventArgs e)
{
    Console.WriteLine("Filen " + e.Name + " er oprettet");
}

void FileRenamed(Object sernder, System.IO.FileSystemEventArgs e)
{
    Console.WriteLine("Filen er renamed til " + e.Name);
}


void FileChanged(Object sernder, System.IO.FileSystemEventArgs e)
{
    Console.WriteLine("Filen " + e.Name + " er ændret");
}

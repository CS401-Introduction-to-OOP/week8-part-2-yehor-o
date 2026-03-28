namespace Week8;

public class FileResource : Resourse, IDisposable
{
    public FileResource(string name) : base(name)
    {
        
    }
    public override void Open()
    {
        IsOpen = true;
        Console.WriteLine($"File resourse {Name} is opened");
    }
    public override void Close()
    {
        IsOpen = false;
        Console.WriteLine($"File resourse {Name} is closed");
    }
    public void Dispose()
    {
        Close();
        Console.WriteLine("Diagnostic message");
    }
}
namespace Week8;

public class NetworkResource : Resourse, IDisposable
{
    public NetworkResource(string name) : base(name)
    {
    }
    public override void Open()
    {
        IsOpen = true;
        Console.WriteLine($"Network resourse {Name} is opened");
    }
    public override void Close()
    {
        IsOpen = false;
        Console.WriteLine($"Network resourse {Name} is closed");
    }
    public void Dispose()
    {
        Close();
        Console.WriteLine("Diagnostic message");
    }
}
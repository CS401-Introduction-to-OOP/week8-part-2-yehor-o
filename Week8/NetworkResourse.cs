namespace Week8;

public class NetworkResource : Resourse, IDisposable
{
    public NetworkResourse(string name) : base(name)
    {
    }
    public override void Open()
    {
        IsOpen = true;
    }
    public override void Close()
    {
        IsOpen = false;
    }
    public void Dispose()
    {
        Close();
        Console.WriteLine("Diagnostic message");
    }
}
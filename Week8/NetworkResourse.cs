namespace Week8;

public class NetworkResourse : Resourse, IDisposable
{
    public void Dispose()
    {
        Close();
    }
}
using System.Xml;

namespace Week8;

public class FileResourse : Resourse, IDisposable
{
    public void Dispose()
    {
        Close();
    }

}
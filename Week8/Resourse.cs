namespace Week8;

public abstract class Resourse
{
    public string Name { get; set; }
    public bool IsOpen { get; protected set; }

    public Resourse(string name)
    {
        Name = name;
        IsOpen = false;
    }
    public abstract void Open();
    public abstract void Close();

}
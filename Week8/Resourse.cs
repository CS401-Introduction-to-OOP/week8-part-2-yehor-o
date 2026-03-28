namespace Week8;

public abstract class Resourse
{
    public string Name { get; set; }
    private bool IsOpen { get; set; }
    public abstract void Open();
    public abstract void Close();

}
using Week8;

public class ResourseManager<T> where T : Resourse
{
    private readonly List<T> _resources = new();
    public void Add(T resource) => _resources.Add(resource);
    public void OpenAll()
    {
        foreach (T resourse in _resources)
        {
            resourse.Open();
        }
    }
    public void CloseAll()
    {
        foreach (T resourse in _resources)
        {
            resourse.Close();
        }
    }
}
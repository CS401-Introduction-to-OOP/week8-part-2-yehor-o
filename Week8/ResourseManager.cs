namespace Week8;

public class ResourseManager<T> where T: Resourse
{
    public void Add(T resourse) => ResourseManager.Add(resourse);

    public void OpenAll();
    public void CloseAll();
}
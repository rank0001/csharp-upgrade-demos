namespace CsharpChangesDemo;

public class Student
{
    public string Nickname
    {
        get => field ?? "No nickname";   // `field` is the backing storage
        set => field = value;
    }
}

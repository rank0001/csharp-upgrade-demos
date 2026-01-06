namespace CsharpChangesDemo;

public class ThreadSafeCounter
{
    private readonly Lock _lock = new Lock();  // NEW: Type-safe lock
    private int _value = 0;

    public int Value
    {
        get
        {
            lock (_lock)
            {
                return _value;
            }
        }
    }

    public void Increment()
    {
        lock (_lock)  // Type-safe, efficient locking
        {
            _value++;
        }
    }
}
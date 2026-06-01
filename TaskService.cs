public class TaskService
{
    private readonly List<TaskItem> _tasks = new List<TaskItem>();
    private int _nextId = 1;

    public List<TaskItem> GetAll()
    {
        return _tasks;
    }

    public TaskItem Add(string title)
    {
        var task = new TaskItem
        {
            Id = _nextId++,
            Title = title
        };

        _tasks.Add(task);
        return task;
    }

    public bool Complete(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);

        if (task == null)
        {
            return false;
        }

        task.IsCompleted = true;
        return true;
    }
}
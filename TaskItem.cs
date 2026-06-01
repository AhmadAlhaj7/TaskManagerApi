public class TaskItem
{
    public int Id {get; set;}
    public string Title {get; set;} = string.Empty;
    public bool IsComplete {get; set;} = false;
    public DateTime CreatedAt {get; set;} = DateTime.UtcNow;
    public bool IsCompleted { get; internal set; }
}
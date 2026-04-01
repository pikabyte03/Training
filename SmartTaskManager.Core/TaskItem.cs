namespace SmartTaskManager.Core;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }
    public DateTime DueDate { get; set; }
    public bool IsCompleted { get; set; }

    public void MarkComplete()
    {
        IsCompleted = true;
    }

    public virtual void UpdateDetails(string title, string desc, string category, DateTime due)
    {
        Title = title;
        Description = desc;
        Category = category;
        DueDate = due;
    }
}
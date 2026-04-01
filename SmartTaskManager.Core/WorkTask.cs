namespace SmartTaskManager.Core;

public class WorkTask : TaskItem
{
    public override void UpdateDetails(string title, string desc, string category, DateTime due)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new InvalidTaskException("Work task must have a title!");

        base.UpdateDetails(title, desc, category, due);
    }
}
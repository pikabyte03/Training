using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("tasks")]
public class TasksController : ControllerBase
{
    private readonly UserTaskManager manager;

    public TasksController(UserTaskManager manager)
    {
        this.manager = manager;
    }

    [HttpGet]
    public IActionResult Get() => Ok(manager.ListTasks());

    [HttpPost]
    public IActionResult Add(TaskItem task)
    {
        manager.AddTask(task.Title, task.Description, task.Category, task.DueDate);
        return Ok();
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, TaskItem task)
    {
        manager.UpdateTask(id, task.Title, task.Description, task.Category, task.DueDate);
        return Ok();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        manager.DeleteTask(id);
        return Ok();
    }
}
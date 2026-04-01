using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartTaskManager.Core;

public class UserTaskManager
{
    private List<TaskItem> tasks = new List<TaskItem>();
    private int nextId = 1;

    public void AddTask(string title, string desc, string category, DateTime due)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new InvalidTaskException("Title cannot be empty!");

        TaskItem task;

        if (category == "Work")
            task = new WorkTask();
        else
            task = new TaskItem();

        task.Id = nextId++;
        task.Title = title;
        task.Description = desc;
        task.Category = category;
        task.DueDate = due;
        task.IsCompleted = false;

        tasks.Add(task);

        Console.WriteLine("Task added!");
    }

    public void UpdateTask(int id, string title, string desc, string category, DateTime due)
    {
        var task = tasks.FirstOrDefault(t => t.Id == id);

        if (task == null)
            throw new TaskNotFoundException("Task not found!");

        task.UpdateDetails(title, desc, category, due);
    }

    public void DeleteTask(int id)
    {
        var task = tasks.FirstOrDefault(t => t.Id == id);

        if (task == null)
            throw new TaskNotFoundException("Task not found!");

        tasks.Remove(task);
    }

    public void CompleteTask(int id)
    {
        var task = tasks.FirstOrDefault(t => t.Id == id);

        if (task == null)
            throw new TaskNotFoundException("Task not found!");

        task.MarkComplete();
    }

    public List<TaskItem> ListTasks()
    {
        return tasks;
    }

    public List<TaskItem> ListByCategory(string category)
    {
        return tasks.Where(t => t.Category == category).ToList();
    }

    public List<TaskItem> GetCompletedTasks()
    {
        return tasks.Where(t => t.IsCompleted).ToList();
    }

    public List<TaskItem> GetByDateRange(DateTime start, DateTime end)
    {
        return tasks.Where(t => t.DueDate >= start && t.DueDate <= end).ToList();
    }

    public void SetTasks(List<TaskItem> loaded)
    {
        tasks = loaded;
        nextId = tasks.Count > 0 ? tasks.Max(t => t.Id) + 1 : 1;
    }
}
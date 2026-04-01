using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace SmartTaskManager.Core;

public class JsonStorage
{
    private string file = "tasks.json";

    public async Task SaveAsync(List<TaskItem> tasks)
    {
        string json = JsonSerializer.Serialize(tasks);
        await File.WriteAllTextAsync(file, json);
    }

    public async Task<List<TaskItem>> LoadAsync()
    {
        if (!File.Exists(file))
            return new List<TaskItem>();

        string json = await File.ReadAllTextAsync(file);
        return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
    }
}
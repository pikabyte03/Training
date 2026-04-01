using System;
using System.Threading.Tasks;
using SmartTaskManager.Core;

class Program
{
    static async Task Main()
    {
        var manager = new UserTaskManager();
        var storage = new JsonStorage();

        var data = await storage.LoadAsync();
        manager.SetTasks(data);

        bool run = true;

        while (run)
        {
            Console.WriteLine("\n--- TASK MANAGER ---");
            Console.WriteLine("1. Add Task");
            Console.WriteLine("2. View Tasks");
            Console.WriteLine("3. Complete Task");
            Console.WriteLine("4. Delete Task");
            Console.WriteLine("5. Filter by Category");
            Console.WriteLine("6. Update Task");
            Console.WriteLine("7. Filter by Due Date");
            Console.WriteLine("8. View Completed Tasks");
            Console.WriteLine("9. Exit");

            Console.Write("Choice: ");
            int choice = int.Parse(Console.ReadLine());

            try
            {
                switch (choice)
                {
                    case 1:
                        Console.Write("Title: ");
                        string title = Console.ReadLine();

                        Console.Write("Desc: ");
                        string desc = Console.ReadLine();

                        Console.Write("Category: ");
                        string cat = Console.ReadLine();

                        Console.Write("Due date (yyyy-mm-dd): ");
                        DateTime due = DateTime.Parse(Console.ReadLine());

                        manager.AddTask(title, desc, cat, due);
                        break;

                    case 2:
                        foreach (var t in manager.ListTasks())
                        {
                            Console.WriteLine($"{t.Id} | {t.Title} | {t.Category} | {t.DueDate.ToShortDateString()} | {(t.IsCompleted ? "Done" : "Pending")}");
                        }
                        break;

                    case 3:
                        Console.Write("Enter ID: ");
                        manager.CompleteTask(int.Parse(Console.ReadLine()));
                        break;

                    case 4:
                        Console.Write("Enter ID: ");
                        manager.DeleteTask(int.Parse(Console.ReadLine()));
                        break;

                    case 5:
                        Console.Write("Category: ");
                        var list = manager.ListByCategory(Console.ReadLine());

                        foreach (var t in list)
                            Console.WriteLine($"{t.Id} | {t.Title}");

                        break;

                    case 6:
                        Console.Write("Enter ID: ");
                        int uid = int.Parse(Console.ReadLine());

                        Console.Write("New Title: ");
                        string utitle = Console.ReadLine();

                        Console.Write("New Desc: ");
                        string udesc = Console.ReadLine();

                        Console.Write("New Category: ");
                        string ucat = Console.ReadLine();

                        Console.Write("New Due Date (yyyy-mm-dd): ");
                        DateTime udue = DateTime.Parse(Console.ReadLine());

                        manager.UpdateTask(uid, utitle, udesc, ucat, udue);
                        break;

                    case 7:
                        Console.Write("Start date (yyyy-mm-dd): ");
                        DateTime start = DateTime.Parse(Console.ReadLine());

                        Console.Write("End date (yyyy-mm-dd): ");
                        DateTime end = DateTime.Parse(Console.ReadLine());

                        var range = manager.GetByDateRange(start, end);

                        foreach (var t in range)
                            Console.WriteLine($"{t.Id} | {t.Title}");

                        break;

                    case 8:
                        var completed = manager.GetCompletedTasks();

                        foreach (var t in completed)
                            Console.WriteLine($"{t.Id} | {t.Title}");

                        break;

                    case 9:
                        await storage.SaveAsync(manager.ListTasks());
                        run = false;
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Operation complete.");
            }
        }
    }
}
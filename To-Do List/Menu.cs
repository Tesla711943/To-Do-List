
using To_Do_List.Models;
using To_Do_List.Servisec;

namespace To_Do_List.UI;
 class Menu
{
    private readonly TaskService _service;

    public Menu(TaskService service)
    {
        _service = service;
    }

    public async Task RunAsync()
    {

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== TASK MANAGER ===");
            Console.WriteLine("1. Все задачи");
            Console.WriteLine("2. Добавить задачу");
            Console.WriteLine("3. Выполнить задачу");
            Console.WriteLine("4. Удалить задачу");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");

            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        {
                            var tasks = await _service.GetAllAsync();

                            foreach (var task in tasks)
                            {
                                var status = task.IsCompleted
                                    ? "[Выполнена]"
                                    : "[Активна]";

                                Console.WriteLine(
                                    $"{task.Id}. {status} {task.Title}");
                            }

                            break;
                        }

                    case "2":
                        {
                            Console.Write("Название: ");
                            var title = Console.ReadLine() ?? "";

                            Console.Write("Описание: ");
                            var description = Console.ReadLine();

                            await _service.CreateAsync(title, description, null, Priority.Medium, null);

                            Console.WriteLine("Задача добавлена!");
                            break;
                        }

                    case "3":
                        {
                            Console.Write("ID задачи: ");

                            if (int.TryParse(
                                Console.ReadLine(), out int id))
                            {
                                await _service.CompleteAsync(id);
                                Console.WriteLine("Задача выполнена!");
                            }

                            break;
                        }

                    case "4":
                        {
                            Console.Write("ID задачи: ");

                            if (int.TryParse(
                                Console.ReadLine(), out int id))
                            {
                                await _service.DeleteAsync(id);
                                Console.WriteLine("Задача удалена!");
                            }

                            break;
                        }

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Неизвестная команда.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

    }
}

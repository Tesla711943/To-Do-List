using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;
using To_Do_List.Data;
using To_Do_List.Models;
using To_Do_List.Repositories;
using To_Do_List.Servisec;

namespace To_Do_List
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var services = new ServiceCollection();
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<ITaskRepository, TaskRepository>();
            services.AddScoped<TaskService>();

            var provader = services.BuildServiceProvider();

            using var scope = provader.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<TaskService>();

            Console.WriteLine("Run");




            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("--[ TASK MANAGER ]--");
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
                            var tasks = await service.GetAllAsync();
                            foreach (var task in tasks)
                            {
                                var status = task.IsCompleted ? "Выполнено" : "В процессе";
                                Console.WriteLine($"{task.Id}.{status} {task.Title}");
                            }
                            break;
                        case "2":
                            Console.WriteLine("Название: ");
                            var title = Console.ReadLine() ?? "";

                            Console.WriteLine("Описание: ");
                            var description = Console.ReadLine();

                            await service.CreateAsync(title, description, null, Priority.Medium, null);
                            Console.WriteLine("Задача добавлена");
                            break;
                        case "3":
                            Console.WriteLine("Id: ");
                            if (int.TryParse(Console.ReadLine(), out var id))
                            {
                                await service.CompleteAsync(id);
                                Console.WriteLine("Задача выполнена");
                            }
                            break;
                        case "4":
                            Console.WriteLine("Id: ");
                            if (int.TryParse(Console.ReadLine(), out var deleteId))
                            {
                                await service.DeleteAsync(deleteId);
                                Console.WriteLine("Задача удалена");
                            }
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Неизвестная команда");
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
}
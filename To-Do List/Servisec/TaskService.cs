using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using To_Do_List.Models;
using To_Do_List.Repositories;

namespace To_Do_List.Servisec
{
    class TaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<List<TaskItem>> GetAllAsync()
        {
            return await _taskRepository.GetAllAsync();
        }

        public async Task<TaskItem> CreateAsync(string title, string? description, DateTime? dueDate, Priority priority, int? categoryId)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Title cannot be empty.");
            }

            var task = new TaskItem
            {
                Title = title.Trim(),
                Description = description ,
                DueDate = dueDate,
                Priority = priority,
                CategoryId = categoryId,
                IsCompleted = false,
                CreateAt = DateTime.UtcNow
            };

            await _taskRepository.AddAsync(task);
            return task;
        }

        public async Task CompleteAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);

            if (task == null)
                throw new Exception("Задача не найдена.");

            task.IsCompleted = true;

            await _taskRepository.UpdateAsync(task);
        }

        public async Task DeleteAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);

            if (task == null)
                throw new Exception("Задача не найдена.");

            await _taskRepository.DeleteAsync(task);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace To_Do_List.Models
{
    class TaskItem
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsCompleted { get; set; }

        public DateTime CreateAt { get; set; } = DateTime.UtcNow;

        public DateTime? DueDate { get; set; }

        public Priority Priority { get; set; } = Priority.Medium;

        public Category? Category { get; set; }
        public int? CategoryId { get; set; }
    }
}

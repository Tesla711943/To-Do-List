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

        public string Title { get; set; }

        public string Description { get; set; }

        public bool IsCompleted { get; set; }

        public DateTime CreateAt { get; set; }

        public DateTime DueDate { get; set; }

        public Priority Priority { get; set; }

        public Category Category { get; set; }

        public int CategoryId { get; set; }
    }
}

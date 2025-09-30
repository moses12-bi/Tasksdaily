using System.ComponentModel.DataAnnotations;

namespace TaskSchedules.Models
{
    public class TaskDto
    {
        [Required]
        public string Title { get; set; } = "";
        [MaxLength(100)]
        public string Description { get; set; } = "";

        [Required]
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public DateTime ScheduledAt { get; set; }
        public bool IsCompleted { get; set; }
    }
}

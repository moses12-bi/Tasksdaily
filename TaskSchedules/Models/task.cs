namespace TaskSchedules.Models
{
    public class task
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set;}= "";
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public DateTime ScheduledAt { get; set; }
        public bool IsCompleted { get; set; }
    }
}
 
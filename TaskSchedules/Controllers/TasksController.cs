using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskSchedules.Models;
using TaskSchedules.Services;

namespace TaskSchedules.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly AppDBContex context;

        public TasksController(AppDBContex context)
        {
            this.context = context;
        }

        [HttpGet]
        public IActionResult GetTasks()
        {
            var tasks = context.Tasks.OrderByDescending(e =>e.Id).ToList();
            return Ok(tasks);
        }

        [HttpGet("{Id}")]
        public IActionResult GetTask(int Id)
        {
            var task = context.Tasks.Find(Id);
            if (task == null)
            {
                return NotFound();
            }
            return Ok(task);
        }

        [HttpPost]
        public IActionResult CreateTask(TaskDto taskDto)
        {
            var task = new task
            {
                Title = taskDto.Title,
                Description = taskDto.Description,
                Start = taskDto.Start,
                End = taskDto.End,
                ScheduledAt = taskDto.ScheduledAt,
                IsCompleted = taskDto.IsCompleted
            };

            context.Tasks.Add(task);
            context.SaveChanges();

            return Ok(task);
        }

        [HttpPut("{Id}")]
       public IActionResult UpdateTask(int Id, TaskDto taskDto)
        {
            var Task = context.Tasks.Find(Id);
            if (Task == null)
            {
                return NotFound();
            }
            Task.Title = taskDto.Title;
            Task.Description = taskDto.Description;
            Task.Start = taskDto.Start;
            Task.End = taskDto.End;
            Task.ScheduledAt = taskDto.ScheduledAt;
            Task.IsCompleted = taskDto.IsCompleted;

            context.SaveChanges();

            return Ok(Task);
        }

        [HttpDelete("{Id}")]
        public IActionResult DeleteTask(int Id)
        {
            var task = context.Tasks.Find(Id);
            if (task == null)
            {
                return NotFound();
            }
            context.Tasks.Remove(task);
            context.SaveChanges();
            return NoContent();
        }

    }
}

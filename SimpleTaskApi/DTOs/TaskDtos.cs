using System.ComponentModel.DataAnnotations;

namespace SimpleTaskApi.DTOs
{
    public class CreateTaskDto
    {
        [Required(ErrorMessage = "Task title jaruri chhe.")]
        [MinLength(3, ErrorMessage = "Title ochha ma ochha 3 akshar nu hovu joiye.")]
        [MaxLength(100, ErrorMessage = "Title 100 akshar thi vadhu na hovu joiye.")]
        public string Title { get; set; } = string.Empty;

        public bool IsCompleted { get; set; } = false;
    }

    // Update mate DTO
    public class UpdateTaskDto
    {
        [Required(ErrorMessage = "Task title jaruri chhe.")]
        [MinLength(3, ErrorMessage = "Title ochha ma ochha 3 akshar nu hovu joiye.")]
        public string Title { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }
    }

    // Output mate DTO (User ne su batavvu chhe te j moklvanu)
    public class TaskResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

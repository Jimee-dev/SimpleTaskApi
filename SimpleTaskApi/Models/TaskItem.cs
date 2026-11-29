namespace SimpleTaskApi.Models
{
    // Inheritance: Base class
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    // Inheriting from BaseEntity
    public class TaskItem : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
    }

    // Login mate nu simple model
    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
    
}

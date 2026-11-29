using SimpleTaskApi.DTOs;
using SimpleTaskApi.Models;
using SimpleTaskApi.Repositories;

namespace SimpleTaskApi.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        // Repository inject karyu (DbContext nahi)
        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<List<TaskResponseDto>> GetAllTasksAsync()
        {
            var tasks = await _taskRepository.GetAllAsync();
            return tasks.Select(t => new TaskResponseDto
            {
                Id = t.Id,
                Title = t.Title,
                IsCompleted = t.IsCompleted,
                CreatedAt = t.CreatedAt
            }).ToList();
        }

        public async Task<TaskResponseDto?> GetTaskByIdAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null) return null;

            return new TaskResponseDto
            {
                Id = task.Id,
                Title = task.Title,
                IsCompleted = task.IsCompleted,
                CreatedAt = task.CreatedAt
            };
        }

        public async Task<TaskResponseDto> AddTaskAsync(CreateTaskDto dto)
        {
            var task = new TaskItem
            {
                Title = dto.Title,
                IsCompleted = dto.IsCompleted
            };

            var createdTask = await _taskRepository.AddAsync(task);

            return new TaskResponseDto
            {
                Id = createdTask.Id,
                Title = createdTask.Title,
                IsCompleted = createdTask.IsCompleted,
                CreatedAt = createdTask.CreatedAt
            };
        }

        public async Task<bool> UpdateTaskAsync(int id, UpdateTaskDto dto)
        {
            var existingTask = await _taskRepository.GetByIdAsync(id);
            if (existingTask == null) return false;

            existingTask.Title = dto.Title;
            existingTask.IsCompleted = dto.IsCompleted;

            await _taskRepository.UpdateAsync(existingTask);
            return true;
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null) return false;

            await _taskRepository.DeleteAsync(task);
            return true;
        }
    }
}

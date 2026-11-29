using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SimpleTaskApi.DTOs;
using SimpleTaskApi.Models;
using SimpleTaskApi.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SimpleTaskApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;
        private readonly IConfiguration _config;

        public TaskController(ITaskService taskService, IConfiguration config)
        {
            _taskService = taskService;
            _config = config;
        }

        // 1. Login API
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request.Username == "admin" && request.Password == "1234")
            {
                var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
                var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                var claims = new[] { new Claim(ClaimTypes.Name, request.Username) };

                var token = new JwtSecurityToken(
                    issuer: _config["Jwt:Issuer"],
                    audience: _config["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddMinutes(30),
                    signingCredentials: credentials);

                return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
            }
            return Unauthorized(new { message = "Invalid username or password!" });
        }

        // 2. GET ALL: Badha tasks lavva
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetTasks()
        {
            var tasks = await _taskService.GetAllTasksAsync();
            return Ok(tasks);
        }

        // 3. GET BY ID: Ek task lavva
        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskById(int id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null) return NotFound(new { message = $"Task ID {id} malyo nathi." });

            return Ok(task);
        }

        // 4. POST: Navo task add karva (Validation automatic check thashe)
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto dto)
        {
            var created = await _taskService.AddTaskAsync(dto);
            return CreatedAtAction(nameof(GetTaskById), new { id = created.Id }, created);
        }

        // 5. PUT: Task update karva
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskDto dto)
        {
            var isUpdated = await _taskService.UpdateTaskAsync(id, dto);
            if (!isUpdated) return NotFound(new { message = $"Task ID {id} malyo nathi." });

            return Ok(new { message = "Task successfully update thai gayo." });
        }

        // 6. DELETE: Task delete karva
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var isDeleted = await _taskService.DeleteTaskAsync(id);
            if (!isDeleted) return NotFound(new { message = $"Task ID {id} malyo nathi." });

            return Ok(new { message = "Task successfully delete thai gayo." });
        }
    }
}

using DB;
using mcv_project2024.Migrations;
using mcv_project2024.Module.DAL;
using mcv_project2024.DO;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace mcv_project2024.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase, ICRUD<User>
    {
        private readonly UserService _userService;  // Injecting UserService

        public UsersController(ApplicationDbContext context, UserService userService)
        {
            _userService = userService;   
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> PUT([FromRoute] int id, [FromBody] User updateDto)
        {
            if (updateDto == null)
            {
                return BadRequest("Invalid user data.");
            }

            var existingUser = await _userService.GetUserByIdAsync(id);
            if (existingUser == null)
            {
                return NotFound("User not found.");
            }

            var result = await _userService.UpdateUserDetailsAsync(updateDto);

            if (!result)
            {
                return BadRequest("User update failed.");
            }

            return Ok("User updated successfully.");

        }


        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DELETE([FromBody] int id)
        {
            var result = await _userService.DeleteUserAsync(id);

            if (!result)
            {
                return NotFound("User not found or deletion failed.");
            }

            return Ok("User deleted successfully.");
        }

        [HttpGet("getById/{id}")]
        public async Task<IActionResult> GET(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            return Ok(user);
        }

        [HttpGet("getBy/{id}")]
        public async Task<IActionResult> GET(string id)
        {
            if (!int.TryParse(id, out int userId))
            {
                return BadRequest("Invalid ID format.");
            }

            return await GET(userId);
        }

        [HttpGet("getAll")]
        public async Task<IActionResult> GET()
        {
            var users = await _userService.GetAllUsersAsync();
            var result = users.Select(u => new
            {
                u.UserId,
                u.FullName,
                u.LastLoginTime
            });
            return Ok(result);
        }


        [HttpPost("create")]
        public async Task<IActionResult> PUT([FromBody] User userDto)
        {
            if (userDto == null)
            {
                return BadRequest("Invalid data.");
            }

            var result = await _userService.CreateUserAsync(userDto);  // שימוש בשירות שהוזרק

            if (!result)
            {
                return BadRequest("User creation failed.");
            }

            return Ok("User created successfully.");
        }

        
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginInfo loginDto)
        {
            if (loginDto == null)
            {
                return BadRequest("Invalid login data.");
            }

            var user = await _userService.LoginAsync(loginDto);  // שימוש בשירות שהוזרק

            if (user == null)
            {
                return Unauthorized("Invalid credentials.");
            }

            return Ok(user);
        }

    }
}
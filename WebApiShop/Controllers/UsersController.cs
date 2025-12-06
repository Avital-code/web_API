using Microsoft.AspNetCore.Mvc;
using Entities;
using Services;
using System.Threading.Tasks;

namespace WebApiShop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUsersService _usersService;
        private readonly IPasswordServices _passwordServices;

        public UsersController(IUsersService usersService, IPasswordServices passwordServices)
        {
            _usersService = usersService;
            _passwordServices = passwordServices;
        }

        // TODO: Implement GetAll method
        // [HttpGet]
        // public async Task<ActionResult<IEnumerable<User>>> GetAll()

        // TODO: Implement GetById method
        // [HttpGet("{id}")]
        // public async Task<ActionResult<User>> GetById(int id)

        [HttpPost]
        public async Task<ActionResult<User>> Post([FromBody] User value)
        {
            User? user = await _usersService.AddNewUser(value);
            if (user == null)
                return BadRequest("Password is too weak");
            return CreatedAtAction(nameof(Post), new { id = user.Id }, user);
        }

        [HttpPost("login")]
        public async Task<ActionResult<User>> Login([FromBody] UpdateUser value)
        {
            User? user = await _usersService.Login(value);
            if (user != null)
            {
                return Ok(user);
            }
            return Unauthorized("Invalid email or password");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] User userToUpdate)
        {
            bool isSuccessful = await _usersService.UpdateUser(id, userToUpdate);
            if (isSuccessful)
            {
                return Ok(userToUpdate);
            }
            return NotFound($"User with ID {id} not found");
        }

        // TODO: Implement Delete method
        // [HttpDelete("{id}")]
        // public async Task<IActionResult> Delete(int id)
    }
}

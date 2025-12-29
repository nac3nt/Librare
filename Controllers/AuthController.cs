using Microsoft.AspNetCore.Mvc;
using Librare.Models.Domain;
using Librare.Models.DTO;
using Librare.Repositories.Interface;

namespace Librare.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        public readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
                _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<User>> Register([FromBody] UserInputDTO userDto, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _authService.Register(userDto.Username, userDto.Password, cancellationToken);

                var userResponse = new UserResponseDTO
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    CreatedAt = user.CreatedAt
                };

                return Created(String.Empty, userResponse);
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("exists"))
            {
                return Conflict(new { message = "Username already exists" });
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<string>> Login([FromBody] UserInputDTO userDto)
        {
            var token =  await _authService.Login(userDto.Username, userDto.Password);

            if (token == null)
            {
                return Unauthorized(new { message = "Invalid username or password" });
            }

            return Ok(new { token });
        }
    }
}

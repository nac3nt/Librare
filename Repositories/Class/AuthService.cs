using Microsoft.EntityFrameworkCore;
using Librare.Data;
using Librare.Models.Domain;
using Librare.Repositories.Interface;
using BCryptNet = BCrypt.Net.BCrypt;

namespace Librare.Repositories.Class
{
    public class AuthService : IAuthService
    {
        public readonly IUserService _userService;
        public readonly ITokenService _tokenService;

        public AuthService(IUserService userService, ITokenService tokenService)
        {
            _userService = userService;
            _tokenService = tokenService;
        }

        public async Task<string?> Login(string username, string password, CancellationToken cancellationToken = default)
        {
            var user = await _userService.FindByNormalizedUsernameAsync(username.ToUpperInvariant(), cancellationToken);

            if (user == null || !BCryptNet.Verify(password, user.PasswordHash))
            {
                return null;
            }

            return _tokenService.CreateTokenForUser(user.UserId, user.Role);
        }

        public async Task<User> Register(string username, string password, CancellationToken cancellationToken = default)
        {
            var normalizedUsername = username.ToUpperInvariant();

            if(await _userService.ExistsByNormalizedUsernameAsync(normalizedUsername, cancellationToken))
            {
                throw new Exception("Username already exists");
            }

            var user = new User
            {
                Username = username,
                NormalizedUsername = normalizedUsername,
                PasswordHash = BCryptNet.HashPassword(password)
            };

            try
            {
                await _userService.AddUserAsync(user, cancellationToken);

            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Username already exists", ex);
            }

            return user;
        }
    }
}



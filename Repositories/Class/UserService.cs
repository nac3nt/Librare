using Microsoft.EntityFrameworkCore;
using Librare.Data;
using Librare.Models.Domain;
using Librare.Repositories.Interface;
using System.Reflection.Metadata.Ecma335;

namespace Librare.Repositories.Class
{
    public class UserService : IUserService
    {
        private readonly AuthDbContext _db;
        public UserService(AuthDbContext db) 
        {
            _db = db;
        }

        public async Task AddUserAsync(User user, CancellationToken cancellationToken = default)
        {
            await _db.Users.AddAsync(user, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> ExistsByNormalizedUsernameAsync(string normalizedUsername, CancellationToken cancellationToken)
        {
            return await _db.Users.AnyAsync(u => u.NormalizedUsername == normalizedUsername, cancellationToken);
        }

        public async Task<User?> FindByNormalizedUsernameAsync(string normalizedUsername, CancellationToken cancellationToken)
        {
            return await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.NormalizedUsername == normalizedUsername, cancellationToken);
        }
    }
}

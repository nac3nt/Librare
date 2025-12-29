using Librare.Models.Domain;

namespace Librare.Repositories.Interface
{
    public interface IUserService
    {
        public Task<bool> ExistsByNormalizedUsernameAsync(string normalizedUsername, CancellationToken cancellationToken = default);
        public Task<User?> FindByNormalizedUsernameAsync(string normalizedUsername, CancellationToken cancellationToken = default);
        public Task AddUserAsync(User user, CancellationToken cancellationToken = default);
    }
}

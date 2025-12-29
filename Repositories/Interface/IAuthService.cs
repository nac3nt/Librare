using System.Threading;
using System.Threading.Tasks;
using Librare.Models.Domain;

namespace Librare.Repositories.Interface
{
    public interface IAuthService
    {
        public Task<User> Register(string username, string password, CancellationToken cancellationToken = default);
        public Task<string?> Login(string username, string password, CancellationToken cancellationToken = default);
    }
}

namespace Librare.Repositories.Interface
{
    public interface ITokenService
    {
        public string CreateTokenForUser(Guid userId, String role);
    }
}

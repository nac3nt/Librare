namespace Librare.Models.Domain
{
    public class User
    {
        public Guid UserId { get; set; }
        public string Username { get; set; } = String.Empty;
        public string NormalizedUsername { get; set; } = String.Empty;
        public string PasswordHash { get; set; } = String.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string Role { get; set; } = "User";
    }
}

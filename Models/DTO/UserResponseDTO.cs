namespace Librare.Models.DTO
{
    public class UserResponseDTO
    {
        public Guid UserId { get; set; }
        public string Username { get; set; } = String.Empty;
        public DateTime CreatedAt { get; set; }
    }
}

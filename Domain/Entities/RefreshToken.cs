namespace Domain.Entities
{
    public class RefreshToken
    {
        public Guid Id { get; set; }
        public string TokenHash { get; set; } = string.Empty;
        public DateTime CreatedAtUtc { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
        public DateTime? RevokeAtUtc { get; set; }
        public string SecurityStamp { get; set; } = string.Empty;

        public User User { get; set; } = null;
        public string UserId { get; set; } = string.Empty;
    }
}

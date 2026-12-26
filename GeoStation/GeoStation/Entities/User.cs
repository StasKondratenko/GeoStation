namespace GeoStation.Entities {
    public class User {
        public Guid Id { get; set; } = Guid.NewGuid();
        public required string Email { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? GoogleSubjectId { get; set; }
        public string? PasswordHash { get; set; }
        public string Role { get; set; } = "User";
        public string? AvatarUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

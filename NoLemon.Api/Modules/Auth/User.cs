namespace NoLemon.Api.Modules.Auth
{
    public enum UserRole
    {
        Driver = 1,
        Workshop = 2
    }
    public class User
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;



    }
}

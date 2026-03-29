namespace Application.Domain.Entities
{
    public class User
    {
        public int UserKey { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public int FailedLoginAttempts { get; set; }

    }
}

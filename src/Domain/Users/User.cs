namespace Domain.Users
{
    public enum Role
    {
        Produtor,
        CoProdutor,
        Gestor
    }

    public class User
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Username { get; private set; }
        public string Password { get; private set; }
        public Role Role { get; private set; }
        public Guid AmapId { get; set; }

        public User(string username, string password, Role role)
        {
            Username = username ?? throw new ArgumentNullException(nameof(username));
            Password = password ?? throw new ArgumentNullException(nameof(password));
            Role = role;
        }

        public void UpdatePassword(string newPassword)
        {
            Password = newPassword ?? throw new ArgumentNullException(nameof(newPassword));
        }

        public void UpdateRole(Role newRole)
        {
            Role = newRole;
        }
    }
}

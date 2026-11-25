namespace JacksonBusinessCenter.Models
{
    public class Utilisateur
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
       public string Role { get; set; } = "User";

        // Agence ihuza na table Agences
        public int AgenceId { get; set; }
        public Agence? Agence { get; set; }
    }
}
namespace UserManagementAPI.Models
{
    public class User
    {
        public int Id { get; set; }             // Unique identifier
        public string Username { get; set; }    // Login name
        public string Email { get; set; }       // Email address
        public string Role { get; set; }        // User role (e.g., Admin, Member)
    }
}

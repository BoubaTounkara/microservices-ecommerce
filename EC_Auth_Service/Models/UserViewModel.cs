namespace EC_Auth_Service.Models
{
    public class UserViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? Adresse { get; set; }
        public string? Telephone { get; set; }
        public string Role { get; set; } = "Client";
    }
}

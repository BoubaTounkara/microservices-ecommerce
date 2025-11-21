using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace EC_User_Service.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        public string? Adresse { get; set; }
        public string? Telephone { get; set; }

        public string Role { get; set; } = "Client";

        // Pour extension future (non utilisé ici directement)
     
    }
}

using System.ComponentModel.DataAnnotations;

namespace Possiable.DTOs
{
    public class LoginDTO
    {
        [EmailAddress]
        public string Email { get; set; }
        [MinLength(8)]
        public string Password { get; set; }
    }
}

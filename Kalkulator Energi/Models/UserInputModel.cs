using System.ComponentModel.DataAnnotations;

namespace Kalkulator_Energi.Models
{
    public class UserInputModel
    {
        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}

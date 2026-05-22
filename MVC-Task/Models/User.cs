using System.ComponentModel.DataAnnotations;

namespace MVC_Task.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [MinLength(4, ErrorMessage = "Name must be at least 4 characters long.")]
        [MaxLength(20, ErrorMessage = "Name cannot exceed 20 characters.")]
        [Display(Name = "Full Name", Prompt = "Enter your full name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [Range(18,99)]
        [Display(Name = "Age", Prompt = "Enter your age")]
        public int Age { get; set; }
        [MinLength(4, ErrorMessage = "City must be at least 4 characters long.")]
        [MaxLength(20, ErrorMessage = "City cannot exceed 20 characters.")]
        [Display(Name = "City", Prompt = "Enter your city")]
        public string? City { get; set; }
    }
}

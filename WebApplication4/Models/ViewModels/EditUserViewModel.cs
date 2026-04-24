using System.ComponentModel.DataAnnotations;

namespace WebApplication4.Models.ViewModels
{
    public class EditUserViewModel
    {
        public string Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string CurrentRole { get; set; }

        public string NewRole { get; set; }
    }
}
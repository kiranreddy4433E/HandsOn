using System.ComponentModel.DataAnnotations;

namespace MVC.Models
{
    public class UpdateEmail
    {
        [Required]
        public int RegistrationId { get; set; }
        [Required]
        [StringLength(30)]
        public string EmailID { get; set; }
    }
}

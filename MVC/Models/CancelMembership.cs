using System.ComponentModel.DataAnnotations;

namespace MVC.Models
{
    public class CancelMembership
    {
        [Required]
        public int RegistrationId { get; set; }
    }
}

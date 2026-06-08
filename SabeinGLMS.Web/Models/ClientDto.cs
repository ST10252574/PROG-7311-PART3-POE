using System.ComponentModel.DataAnnotations;

namespace SabeinGLMS.Web.Models
{
    public class ClientDto
    {
        public int ClientId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Contact Details")]
        public string ContactDetails { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Region { get; set; } = string.Empty;

        public List<ContractDto>? Contracts { get; set; }
    }
}

using SabeinGLMS.Web.Enums;
using System.ComponentModel.DataAnnotations;

namespace SabeinGLMS.Web.Models
{
    public class ContractDto
    {
        public int ContractId { get; set; }

        [Required]
        public int ClientId { get; set; }

        public ClientDto? Client { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        public ContractStatus Status { get; set; }

        [Required]
        [Display(Name = "Service Level")]
        public string ServiceLevel { get; set; } = string.Empty;

        [Display(Name = "Signed Agreement")]
        public string? SignedAgreementFilePath { get; set; }

        public List<ServiceRequestDto>? ServiceRequests { get; set; }
    }
}

using SabeinGLMS.Web.Enums;
using System.ComponentModel.DataAnnotations;

namespace SabeinGLMS.Web.Models
{
    public class ServiceRequestDto
    {
        public int ServiceRequestId { get; set; }

        [Required]
        public int ContractId { get; set; }

        public ContractDto? Contract { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public decimal CostUsd { get; set; }

        public decimal ExchangeRateUsed { get; set; }

        public decimal CostZar { get; set; }

        [Required]
        public ServiceRequestStatus Status { get; set; }
    }
}

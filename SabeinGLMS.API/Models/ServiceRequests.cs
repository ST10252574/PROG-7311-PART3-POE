using SabeinGLMS.API.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SabeinGLMS.API.Models
{
    public class ServiceRequest
    {
        [Key]
        public int ServiceRequestId { get; set; }

        [Required]
        public int ContractId { get; set; }

        public Contract? Contract { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal CostUsd { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ExchangeRateUsed { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal CostZar { get; set; }

        [Required]
        public ServiceRequestStatus Status { get; set; }
    }
}

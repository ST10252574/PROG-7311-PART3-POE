using SabeinGLMS.API.Enums;
using SabeinGLMS.API.Models;
using SabeinGLMS.API.Services;
using Xunit;

namespace SabeinGLMS.Tests.Unit
{
    public class ContractRulesServiceTests
    {
        private readonly ContractRulesService _service = new();

        private static Contract MakeContract(ContractStatus status) => new()
        {
            ContractId = 1,
            ClientId = 1,
            Status = status,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddYears(1),
            ServiceLevel = "Standard"
        };

        [Fact]
        public void CanCreateServiceRequest_ActiveContract_ReturnsTrue()
        {
            Assert.True(_service.CanCreateServiceRequest(MakeContract(ContractStatus.Active)));
        }

        [Fact]
        public void CanCreateServiceRequest_DraftContract_ReturnsTrue()
        {
            Assert.True(_service.CanCreateServiceRequest(MakeContract(ContractStatus.Draft)));
        }

        [Fact]
        public void CanCreateServiceRequest_ExpiredContract_ReturnsFalse()
        {
            Assert.False(_service.CanCreateServiceRequest(MakeContract(ContractStatus.Expired)));
        }

        [Fact]
        public void CanCreateServiceRequest_OnHoldContract_ReturnsFalse()
        {
            Assert.False(_service.CanCreateServiceRequest(MakeContract(ContractStatus.OnHold)));
        }
    }
}

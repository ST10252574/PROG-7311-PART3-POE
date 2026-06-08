using SabeinGLMS.API.Enums;
using SabeinGLMS.API.Models;

namespace SabeinGLMS.API.Services
{
    public class ContractRulesService : IContractRulesService
    {
        public bool CanCreateServiceRequest(Contract contract)
        {
            return contract.Status != ContractStatus.Expired &&
                   contract.Status != ContractStatus.OnHold;
        }
    }
}

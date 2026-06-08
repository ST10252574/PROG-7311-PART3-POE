using SabeinGLMS.API.Models;

namespace SabeinGLMS.API.Services
{
    public interface IContractRulesService
    {
        bool CanCreateServiceRequest(Contract contract);
    }
}

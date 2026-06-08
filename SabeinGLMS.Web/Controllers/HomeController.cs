using Microsoft.AspNetCore.Mvc;
using SabeinGLMS.Web.Services;

namespace SabeinGLMS.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IGlmsApiService _api;

        public HomeController(IGlmsApiService api)
        {
            _api = api;
        }

        public async Task<IActionResult> Index()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
                return RedirectToAction("Login", "Auth");

            try
            {
                var clients = await _api.GetClientsAsync();
                var contracts = await _api.GetContractsAsync();
                var requests = await _api.GetServiceRequestsAsync();

                ViewBag.ClientCount = clients.Count;
                ViewBag.ContractCount = contracts.Count;
                ViewBag.ActiveContracts = contracts.Count(c => c.Status == Enums.ContractStatus.Active);
                ViewBag.RequestCount = requests.Count;
            }
            catch
            {
                ViewBag.ClientCount = 0;
                ViewBag.ContractCount = 0;
                ViewBag.ActiveContracts = 0;
                ViewBag.RequestCount = 0;
            }

            return View();
        }
    }
}

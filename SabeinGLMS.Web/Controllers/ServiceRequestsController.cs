using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SabeinGLMS.Web.Services;
using SabeinGLMS.Web.ViewModels;

namespace SabeinGLMS.Web.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly IGlmsApiService _api;

        public ServiceRequestsController(IGlmsApiService api)
        {
            _api = api;
        }

        private IActionResult? RequireLogin()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
                return RedirectToAction("Login", "Auth");
            return null;
        }

        public async Task<IActionResult> Index()
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            var requests = await _api.GetServiceRequestsAsync();
            return View(requests);
        }

        public async Task<IActionResult> Details(int id)
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            var request = await _api.GetServiceRequestAsync(id);
            if (request == null) return NotFound();
            return View(request);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            var contracts = await _api.GetContractsAsync();
            var vm = new ServiceRequestCreateViewModel
            {
                Contracts = contracts.Select(c => new SelectListItem
                {
                    Value = c.ContractId.ToString(),
                    Text = $"{c.Client?.Name ?? "Unknown"} — Contract #{c.ContractId} ({c.Status})"
                })
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequestCreateViewModel vm)
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            if (!ModelState.IsValid)
            {
                var contracts2 = await _api.GetContractsAsync();
                vm.Contracts = contracts2.Select(c => new SelectListItem
                {
                    Value = c.ContractId.ToString(),
                    Text = $"{c.Client?.Name ?? "Unknown"} — Contract #{c.ContractId} ({c.Status})"
                });
                return View(vm);
            }

            var payload = new CreateServiceRequestPayload
            {
                ContractId = vm.ContractId,
                Description = vm.Description,
                CostUsd = vm.CostUsd,
                Status = vm.Status
            };

            var created = await _api.CreateServiceRequestAsync(payload);
            if (created == null)
            {
                ModelState.AddModelError(string.Empty,
                    "Failed to create service request. Check the contract status (Expired/On Hold contracts are blocked).");
                var contracts3 = await _api.GetContractsAsync();
                vm.Contracts = contracts3.Select(c => new SelectListItem
                {
                    Value = c.ContractId.ToString(),
                    Text = $"{c.Client?.Name ?? "Unknown"} — Contract #{c.ContractId} ({c.Status})"
                });
                return View(vm);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            var request = await _api.GetServiceRequestAsync(id);
            if (request == null) return NotFound();
            return View(request);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            await _api.DeleteServiceRequestAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetExchangeRate()
        {
            var redirect = RequireLogin();
            if (redirect != null) return Json(new { error = "Unauthorized" });

            var rate = await _api.GetExchangeRateAsync();
            return Json(new { rate });
        }
    }
}

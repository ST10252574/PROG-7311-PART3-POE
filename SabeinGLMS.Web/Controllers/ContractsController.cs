using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SabeinGLMS.Web.Enums;
using SabeinGLMS.Web.Models;
using SabeinGLMS.Web.Services;

namespace SabeinGLMS.Web.Controllers
{
    public class ContractsController : Controller
    {
        private readonly IGlmsApiService _api;

        public ContractsController(IGlmsApiService api)
        {
            _api = api;
        }

        private IActionResult? RequireLogin()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
                return RedirectToAction("Login", "Auth");
            return null;
        }

        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, string? status)
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            ContractStatus? statusEnum = null;
            if (!string.IsNullOrEmpty(status) && Enum.TryParse<ContractStatus>(status, out var parsed))
                statusEnum = parsed;

            var contracts = await _api.GetContractsAsync(startDate, endDate, statusEnum);
            return View(contracts);
        }

        public async Task<IActionResult> Details(int id)
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            var contract = await _api.GetContractAsync(id);
            if (contract == null) return NotFound();
            return View(contract);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            var clients = await _api.GetClientsAsync();
            ViewBag.ClientId = new SelectList(clients, "ClientId", "Name");
            return View(new ContractDto { StartDate = DateTime.Today, EndDate = DateTime.Today.AddYears(1) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ContractDto contract, IFormFile? signedAgreement)
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            if (!ModelState.IsValid)
            {
                var clients = await _api.GetClientsAsync();
                ViewBag.ClientId = new SelectList(clients, "ClientId", "Name", contract.ClientId);
                return View(contract);
            }

            var created = await _api.CreateContractAsync(contract);
            if (created == null)
            {
                ModelState.AddModelError(string.Empty, "Failed to create contract.");
                var clients = await _api.GetClientsAsync();
                ViewBag.ClientId = new SelectList(clients, "ClientId", "Name", contract.ClientId);
                return View(contract);
            }

            if (signedAgreement != null && signedAgreement.Length > 0)
            {
                var ext = Path.GetExtension(signedAgreement.FileName).ToLowerInvariant();
                if (ext != ".pdf")
                {
                    ModelState.AddModelError(string.Empty, "Only PDF files are allowed.");
                    var clients2 = await _api.GetClientsAsync();
                    ViewBag.ClientId = new SelectList(clients2, "ClientId", "Name", contract.ClientId);
                    return View(contract);
                }
                await _api.UploadContractAgreementAsync(created.ContractId, signedAgreement);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            var contract = await _api.GetContractAsync(id);
            if (contract == null) return NotFound();

            var clients = await _api.GetClientsAsync();
            ViewBag.ClientId = new SelectList(clients, "ClientId", "Name", contract.ClientId);
            return View(contract);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ContractDto contract, IFormFile? signedAgreement)
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            if (!ModelState.IsValid)
            {
                var clients = await _api.GetClientsAsync();
                ViewBag.ClientId = new SelectList(clients, "ClientId", "Name", contract.ClientId);
                return View(contract);
            }

            var updated = await _api.UpdateContractAsync(id, contract);
            if (updated == null)
            {
                ModelState.AddModelError(string.Empty, "Failed to update contract.");
                var clients = await _api.GetClientsAsync();
                ViewBag.ClientId = new SelectList(clients, "ClientId", "Name", contract.ClientId);
                return View(contract);
            }

            if (signedAgreement != null && signedAgreement.Length > 0)
                await _api.UploadContractAgreementAsync(id, signedAgreement);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            var contract = await _api.GetContractAsync(id);
            if (contract == null) return NotFound();
            return View(contract);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            await _api.DeleteContractAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> DownloadAgreement(int id)
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            var bytes = await _api.DownloadContractAgreementAsync(id);
            if (bytes == null) return NotFound();
            return File(bytes, "application/pdf", $"contract_{id}_agreement.pdf");
        }
    }
}

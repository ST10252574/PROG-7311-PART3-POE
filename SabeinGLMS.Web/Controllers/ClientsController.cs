using Microsoft.AspNetCore.Mvc;
using SabeinGLMS.Web.Models;
using SabeinGLMS.Web.Services;

namespace SabeinGLMS.Web.Controllers
{
    public class ClientsController : Controller
    {
        private readonly IGlmsApiService _api;

        public ClientsController(IGlmsApiService api)
        {
            _api = api;
        }

        private IActionResult RequireLogin()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
                return RedirectToAction("Login", "Auth");
            return null!;
        }

        public async Task<IActionResult> Index()
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            var clients = await _api.GetClientsAsync();
            return View(clients);
        }

        public async Task<IActionResult> Details(int id)
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            var client = await _api.GetClientAsync(id);
            if (client == null) return NotFound();
            return View(client);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;
            return View(new ClientDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClientDto client)
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            if (!ModelState.IsValid) return View(client);

            var created = await _api.CreateClientAsync(client);
            if (created == null)
            {
                ModelState.AddModelError(string.Empty, "Failed to create client. Please try again.");
                return View(client);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            var client = await _api.GetClientAsync(id);
            if (client == null) return NotFound();
            return View(client);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ClientDto client)
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            if (!ModelState.IsValid) return View(client);

            var updated = await _api.UpdateClientAsync(id, client);
            if (updated == null)
            {
                ModelState.AddModelError(string.Empty, "Failed to update client.");
                return View(client);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            var client = await _api.GetClientAsync(id);
            if (client == null) return NotFound();
            return View(client);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var redirect = RequireLogin();
            if (redirect != null) return redirect;

            await _api.DeleteClientAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

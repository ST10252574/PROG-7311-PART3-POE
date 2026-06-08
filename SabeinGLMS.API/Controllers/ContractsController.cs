using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SabeinGLMS.API.Enums;
using SabeinGLMS.API.Models;
using SabeinGLMS.API.Services;

namespace SabeinGLMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ContractsController : ControllerBase
    {
        private readonly IContractRepository _repo;
        private readonly IFileService _fileService;

        public ContractsController(IContractRepository repo, IFileService fileService)
        {
            _repo = repo;
            _fileService = fileService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] ContractStatus? status)
        {
            var contracts = await _repo.GetAllAsync(startDate, endDate, status);
            return Ok(contracts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var contract = await _repo.GetByIdAsync(id);
            if (contract == null)
                return NotFound(new { message = $"Contract {id} not found." });
            return Ok(contract);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Contract contract)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _repo.CreateAsync(contract);
            return CreatedAtAction(nameof(GetById), new { id = created.ContractId }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Contract contract)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _repo.UpdateAsync(id, contract);
            if (updated == null)
                return NotFound(new { message = $"Contract {id} not found." });

            return Ok(updated);
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusRequest request)
        {
            if (!Enum.TryParse<ContractStatus>(request.Status, true, out var newStatus))
                return BadRequest(new { message = $"Invalid status value: {request.Status}" });

            var updated = await _repo.UpdateStatusAsync(id, newStatus);
            if (updated == null)
                return NotFound(new { message = $"Contract {id} not found." });

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { message = $"Contract {id} not found." });

            return NoContent();
        }

        [HttpPost("{id}/upload")]
        public async Task<IActionResult> UploadAgreement(int id, IFormFile file)
        {
            var contract = await _repo.GetByIdAsync(id);
            if (contract == null)
                return NotFound(new { message = $"Contract {id} not found." });

            try
            {
                var path = await _fileService.SaveContractPdfAsync(file);
                contract.SignedAgreementFilePath = path;
                await _repo.UpdateAsync(id, contract);
                return Ok(new { filePath = path });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id}/download")]
        public async Task<IActionResult> DownloadAgreement(int id)
        {
            var contract = await _repo.GetByIdAsync(id);
            if (contract == null || string.IsNullOrWhiteSpace(contract.SignedAgreementFilePath))
                return NotFound(new { message = "No signed agreement found for this contract." });

            var fullPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                contract.SignedAgreementFilePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

            if (!System.IO.File.Exists(fullPath))
                return NotFound(new { message = "File not found on server." });

            var fileBytes = await System.IO.File.ReadAllBytesAsync(fullPath);
            return File(fileBytes, "application/pdf", Path.GetFileName(fullPath));
        }
    }

    public class UpdateStatusRequest
    {
        public string Status { get; set; } = string.Empty;
    }
}

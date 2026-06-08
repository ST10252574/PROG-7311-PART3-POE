using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SabeinGLMS.API.Data;
using SabeinGLMS.API.Enums;
using SabeinGLMS.API.Models;
using SabeinGLMS.API.Services;

namespace SabeinGLMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ServiceRequestsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrencyService _currencyService;
        private readonly IContractRulesService _contractRules;

        public ServiceRequestsController(
            ApplicationDbContext context,
            ICurrencyService currencyService,
            IContractRulesService contractRules)
        {
            _context = context;
            _currencyService = currencyService;
            _contractRules = contractRules;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var requests = await _context.ServiceRequests
                .Include(sr => sr.Contract)
                .ThenInclude(c => c!.Client)
                .ToListAsync();
            return Ok(requests);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var request = await _context.ServiceRequests
                .Include(sr => sr.Contract)
                .FirstOrDefaultAsync(sr => sr.ServiceRequestId == id);

            if (request == null)
                return NotFound(new { message = $"Service request {id} not found." });

            return Ok(request);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateServiceRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var contract = await _context.Contracts.FindAsync(dto.ContractId);
            if (contract == null)
                return NotFound(new { message = $"Contract {dto.ContractId} not found." });

            if (!_contractRules.CanCreateServiceRequest(contract))
                return BadRequest(new { message = "Cannot create a service request for an Expired or On Hold contract." });

            decimal rate;
            try
            {
                rate = await _currencyService.GetUsdToZarRateAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(503, new { message = $"Currency API unavailable: {ex.Message}" });
            }

            var costZar = _currencyService.ConvertUsdToZar(dto.CostUsd, rate);

            var entity = new ServiceRequest
            {
                ContractId = dto.ContractId,
                Description = dto.Description,
                CostUsd = dto.CostUsd,
                ExchangeRateUsed = rate,
                CostZar = costZar,
                Status = dto.Status
            };

            _context.ServiceRequests.Add(entity);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = entity.ServiceRequestId }, entity);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.ServiceRequests.FindAsync(id);
            if (entity == null)
                return NotFound(new { message = $"Service request {id} not found." });

            _context.ServiceRequests.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("exchange-rate")]
        public async Task<IActionResult> GetExchangeRate()
        {
            try
            {
                var rate = await _currencyService.GetUsdToZarRateAsync();
                return Ok(new { rate });
            }
            catch (Exception ex)
            {
                return StatusCode(503, new { message = ex.Message });
            }
        }
    }

    public class CreateServiceRequestDto
    {
        public int ContractId { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal CostUsd { get; set; }
        public ServiceRequestStatus Status { get; set; }
    }
}

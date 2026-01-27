using Denuncias.Api.Services;
using Denuncias.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Denuncias.Api.Controllers
{
    [ApiController]
    [Route("api/metrics")]
    [Authorize(Roles = "Supervisor")]
    public class MetricsController: ControllerBase
    {
        private readonly IMetricsService _service;

        public MetricsController(IMetricsService service)
        {
            _service = service;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var data = await _service.GetDashboardAsync();
            return Ok(data);
        }
    }
}

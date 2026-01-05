using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManager.BLL.Interfaces;

namespace StudentManager.API.Controllers
{
    // Sets the base route to 'api/Dashboard'
    [Route("api/[controller]")]
    [ApiController]
    // Restricts access to authenticated users only
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _service;

        // Injects the Dashboard Service via Dependency Injection
        public DashboardController(IDashboardService service) { _service = service; }

        // Maps GET requests to 'api/Dashboard/stats'
        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            // Retrieves dashboard statistics asynchronously from the service
            var stats = await _service.GetDashboardStatsAsync();
            return Ok(stats);
        }
    }
}
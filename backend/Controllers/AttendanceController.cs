using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ems.Backend.Models;
using Ems.Backend.Services;

namespace Ems.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _svc;
        public AttendanceController(IAttendanceService svc) { _svc = svc; }

        [HttpPost("mark")]
        public async Task<IActionResult> Mark(Attendance att) => Ok(await _svc.Mark(att));

        [HttpGet("employee/{id}")]
        public async Task<IActionResult> ByEmployee(int id) => Ok(await _svc.GetByEmployee(id));

        [HttpGet("range")]
        public async Task<IActionResult> Range([FromQuery] DateTime from, [FromQuery] DateTime to) => Ok(await _svc.GetByDateRange(from, to));
    }
}

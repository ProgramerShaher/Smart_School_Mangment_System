using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.DTOs.Dashboard;
using Smart_School_Managment_System.Application.Interfaces;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        /// <summary>
        /// الحصول على ملخص لوحة القيادة
        /// </summary>
        /// <returns>أرقام وإحصائيات عامة</returns>
        [HttpGet("summary")]
        public async Task<ActionResult<DashboardSummaryDto>> GetSummary()
        {
            // Optional: Limit access to Admin/Manager
            // if (!User.IsInRole("Admin") && !User.IsInRole("Manager")) return Forbid();
            
            var summary = await _dashboardService.GetSummaryAsync();
            return Ok(summary);
        }

        /// <summary>
        /// الحصول على بيانات الرسوم البيانية
        /// </summary>
        /// <returns>بيانات للـ Charts</returns>
        [HttpGet("charts")]
        public async Task<ActionResult<DashboardChartsDto>> GetCharts()
        {
            var charts = await _dashboardService.GetChartsAsync();
            return Ok(charts);
        }

        /// <summary>
        /// الحصول على اللوحة كاملة (ملخص + رسوم)
        /// </summary>
        [HttpGet("full")]
        public async Task<ActionResult<DashboardFullResponseDto>> GetFullDashboard()
        {
            var full = await _dashboardService.GetFullDashboardAsync();
            return Ok(full);
        }
    }
}

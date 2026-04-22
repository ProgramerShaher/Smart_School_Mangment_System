using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Core.Interfaces.Services;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    [Authorize(Roles = "SuperAdmin,Admin,Manager,Accountant")]
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportingService _reportingService;

        public ReportsController(IReportingService reportingService)
        {
            _reportingService = reportingService;
        }

        /// <summary>
        /// تحميل تقرير الطلاب (CSV)
        /// </summary>
        [HttpGet("students")]
        public async Task<IActionResult> DownloadStudentReport()
        {
            var fileContent = await _reportingService.GenerateStudentReportAsync();
            return File(fileContent, "text/csv", $"Students_Report_{System.DateTime.Now:yyyyMMdd}.csv");
        }

        /// <summary>
        /// تحميل التقرير المالي (CSV)
        /// </summary>
        [HttpGet("financial")]
        public async Task<IActionResult> DownloadFinancialReport()
        {
            var fileContent = await _reportingService.GenerateFinancialReportAsync();
            return File(fileContent, "text/csv", $"Financial_Report_{System.DateTime.Now:yyyyMMdd}.csv");
        }
    }
}

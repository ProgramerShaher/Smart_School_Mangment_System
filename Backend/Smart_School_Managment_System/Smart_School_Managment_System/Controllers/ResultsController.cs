using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Queries.Exams;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// وحدة تحكم النتائج والتقارير
    /// </summary>
    [ApiController]
    [Route("api/results")]
    public class ResultsController : BaseApiController
    {
        public ResultsController(IMediator mediator) : base(mediator)
        {
        }

        /// <summary>
        /// كشف درجات الطالب (شهادة الطالب)
        /// </summary>
        [HttpGet("student-report/{studentId}")]
        [ProducesResponseType(200)]
        [Authorize(Policy = "Results.View")]
        public async Task<IActionResult> GetStudentReport(long studentId, [FromQuery] long academicYearId, [FromQuery] int? term)
        {
            var query = new GetStudentReportQuery 
            { 
                StudentId = studentId, 
                AcademicYearId = academicYearId,
                Term = term
            };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// تقرير إحصائي للامتحان
        /// </summary>
        [HttpGet("class-statistics/{examId}")]
        [ProducesResponseType(200)]
        [Authorize(Policy = "Results.Statistics")]
        public async Task<IActionResult> GetClassStatistics(long examId)
        {
            var query = new GetClassStatisticsQuery { ExamId = examId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// قائمة أوائل الطلاب
        /// </summary>
        [HttpGet("top-students/{gradeId}")]
        [ProducesResponseType(200)]
        [Authorize(Policy = "Results.View")]
        public async Task<IActionResult> GetTopStudents(long gradeId, [FromQuery] long academicYearId, [FromQuery] int? term, [FromQuery] int topCount = 10)
        {
            var query = new GetTopStudentsQuery 
            { 
                GradeId = gradeId, 
                AcademicYearId = academicYearId,
                Term = term,
                TopCount = topCount
            };
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.DTOs.Students;
using Smart_School_Managment_System.Application.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// Student Promotion Controller - إدارة ترقية ونقل الطلاب
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class PromotionController : ControllerBase
    {
        private readonly IPromotionService _promotionService;

        public PromotionController(IPromotionService promotionService)
        {
            _promotionService = promotionService;
        }

        /// <summary>
        /// ترقية طالب واحد للسنة/الصف التالي
        /// Promote a single student to next grade/year
        /// </summary>
        /// <param name="request">بيانات الترقية</param>
        /// <returns>التسجيل الجديد</returns>
        [HttpPost("promote-student")]
        [ProducesResponseType(typeof(EnrollmentDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> PromoteStudent([FromBody] PromoteStudentRequest request)
        {
            try
            {
                var result = await _promotionService.PromoteStudentAsync(
                    request.StudentId,
                    request.TargetSectionId,
                    request.TargetAcademicYearId,
                    request.Notes);

                return Ok(new
                {
                    success = true,
                    message = "تمت ترقية الطالب بنجاح",
                    data = result
                });
            }
            catch (System.InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"خطأ في الخادم: {ex.Message}" });
            }
        }

        /// <summary>
        /// ترقية جماعية لجميع طلاب شعبة معينة
        /// Bulk promote all students in a section
        /// </summary>
        /// <param name="request">بيانات الترقية الجماعية</param>
        /// <returns>قائمة التسجيلات الجديدة</returns>
        [HttpPost("promote-section")]
        [ProducesResponseType(typeof(List<EnrollmentDto>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> PromoteSection([FromBody] PromoteSectionRequest request)
        {
            try
            {
                var results = await _promotionService.PromoteSectionAsync(
                    request.SourceSectionId,
                    request.TargetGradeId,
                    request.TargetAcademicYearId);

                return Ok(new
                {
                    success = true,
                    message = $"تمت ترقية {results.Count} طالب بنجاح",
                    data = results
                });
            }
            catch (System.InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"خطأ في الخادم: {ex.Message}" });
            }
        }

        /// <summary>
        /// نقل طالب من شعبة لأخرى في نفس السنة
        /// Transfer student to another section in same year
        /// </summary>
        /// <param name="request">بيانات النقل</param>
        /// <returns>التسجيل الجديد</returns>
        [HttpPost("transfer-student")]
        [ProducesResponseType(typeof(EnrollmentDto), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> TransferStudent([FromBody] TransferStudentRequest request)
        {
            try
            {
                var result = await _promotionService.TransferStudentAsync(
                    request.StudentId,
                    request.TargetSectionId,
                    request.Notes);

                return Ok(new
                {
                    success = true,
                    message = "تم نقل الطالب بنجاح",
                    data = result
                });
            }
            catch (System.InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"خطأ في الخادم: {ex.Message}" });
            }
        }
    }

    #region Request DTOs

    /// <summary>
    /// طلب ترقية طالب
    /// </summary>
    public class PromoteStudentRequest
    {
        /// <summary>
        /// معرف الطالب
        /// </summary>
        public int StudentId { get; set; }

        /// <summary>
        /// معرف الشعبة المستهدفة
        /// </summary>
        public int TargetSectionId { get; set; }

        /// <summary>
        /// معرف السنة الدراسية المستهدفة
        /// </summary>
        public int TargetAcademicYearId { get; set; }

        /// <summary>
        /// ملاحظات الترقية
        /// </summary>
        public string? Notes { get; set; }
    }

    /// <summary>
    /// طلب ترقية جماعية
    /// </summary>
    public class PromoteSectionRequest
    {
        /// <summary>
        /// معرف الشعبة المصدر
        /// </summary>
        public int SourceSectionId { get; set; }

        /// <summary>
        /// معرف الصف المستهدف
        /// </summary>
        public int TargetGradeId { get; set; }

        /// <summary>
        /// معرف السنة الدراسية المستهدفة
        /// </summary>
        public int TargetAcademicYearId { get; set; }
    }

    /// <summary>
    /// طلب نقل طالب
    /// </summary>
    public class TransferStudentRequest
    {
        /// <summary>
        /// معرف الطالب
        /// </summary>
        public int StudentId { get; set; }

        /// <summary>
        /// معرف الشعبة المستهدفة
        /// </summary>
        public int TargetSectionId { get; set; }

        /// <summary>
        /// سبب النقل
        /// </summary>
        public string? Notes { get; set; }
    }

    #endregion
}

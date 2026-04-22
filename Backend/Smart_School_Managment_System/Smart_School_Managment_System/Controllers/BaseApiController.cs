using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// Controller أساسي لجميع Controllers في API
    /// يوفر خاصية IMediator مشتركة لتسهيل الوصول إليها
    /// يقلل من تكرار الكود في Controllers الأخرى
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseApiController : ControllerBase
    {
        /// <summary>
        /// خاصية IMediator المشتركة
        /// يمكن لجميع Controllers الموروثة الوصول إليها
        /// تستخدم لإرسال Commands و Queries إلى Handlers
        /// </summary>
        protected readonly IMediator _mediator;

        /// <summary>
        /// Constructor يحقن IMediator
        /// </summary>
        /// <param name="mediator">IMediator من Dependency Injection</param>
        protected BaseApiController(IMediator mediator)
        {
            _mediator = mediator;
        }
    }
}

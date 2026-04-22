using MediatR;

namespace Smart_School_Managment_System.Application.Commands.Students
{
    /// <summary>
    /// أمر حذف طالب (Soft Delete) - Delete Student Command
    /// يستخدم مع MediatR لتطبيق نمط CQRS
    /// يقوم بتعيين IsDeleted = true فقط (لا يحذف السجل فيزيائياً)
    /// يرجع true إذا نجح الحذف، false إذا لم يتم العثور على الطالب
    /// </summary>
    public class DeleteStudentCommand : IRequest<bool>
    {
        /// <summary>
        /// المعرف الفريد للطالب المراد حذفه
        /// </summary>
        public long Id { get; set; }
    }
}

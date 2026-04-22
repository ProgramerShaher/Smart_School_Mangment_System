using MediatR;
using Smart_School_Managment_System.Application.DTOs.Parents;

namespace Smart_School_Managment_System.Application.Commands.Parents
{
    /// <summary>
    /// أمر إنشاء ولي أمر جديد
    /// </summary>
    public class CreateParentCommand : IRequest<ParentDto>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FirstNameAr { get; set; }
        public string LastNameAr { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Relationship { get; set; }
        public string Occupation { get; set; }
        public string WorkPhone { get; set; }
        public string NationalId { get; set; }
        public System.DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; }
    }

    /// <summary>
    /// أمر تحديث بيانات ولي الأمر
    /// </summary>
    public class UpdateParentCommand : IRequest<ParentDto>
    {
        public long Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FirstNameAr { get; set; }
        public string LastNameAr { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Relationship { get; set; }
        public string Occupation { get; set; }
        public string WorkPhone { get; set; }
        public string NationalId { get; set; }
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// أمر حذف ولي الأمر
    /// </summary>
    public class DeleteParentCommand : IRequest<bool>
    {
        public long Id { get; set; }
    }

    /// <summary>
    /// أمر ربط ولي الأمر بطالب
    /// </summary>
    public class LinkParentToStudentCommand : IRequest<bool>
    {
        public long ParentId { get; set; }
        public long StudentId { get; set; }
        public string Relationship { get; set; }
        public bool IsPrimaryContact { get; set; }
    }
}

using System;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.DTOs.Parents
{
    /// <summary>
    /// DTO كامل لعرض بيانات ولي الأمر
    /// </summary>
    public class ParentDto
    {
        public long Id { get; set; }
        public string FullName { get; set; }
        public string FullNameAr { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Relationship { get; set; }
        public string Occupation { get; set; }
        public string WorkPhone { get; set; }
        public string NationalId { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// DTO لإنشاء ولي أمر جديد
    /// </summary>
    public class CreateParentDto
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
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; }
    }

    /// <summary>
    /// DTO لتحديث بيانات ولي الأمر
    /// </summary>
    public class UpdateParentDto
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
    /// DTO لعرض ولي الأمر مع قائمة أبنائه
    /// </summary>
    public class ParentStudentsDto
    {
        public long ParentId { get; set; }
        public string ParentName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public List<ParentStudentInfo> Students { get; set; }
    }

    /// <summary>
    /// معلومات الطالب المرتبط بولي الأمر
    /// </summary>
    public class ParentStudentInfo
    {
        public long StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentNameAr { get; set; }
        public string ClassName { get; set; }
        public string SectionName { get; set; }
        public string Relationship { get; set; }
    }
}

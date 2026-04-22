using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Smart_School_Managment_System.Core.Entities;
using Smart_School_Managment_System.Core.Entities.Academic;
using Smart_School_Managment_System.Core.Entities.Attendance;
using Smart_School_Managment_System.Core.Entities.Communication;
using Smart_School_Managment_System.Core.Entities.Exams;
using Smart_School_Managment_System.Core.Entities.Fees;
using Smart_School_Managment_System.Core.Entities.HR;
using Smart_School_Managment_System.Core.Entities.Library;
using Smart_School_Managment_System.Core.Entities.Notifications;
using Smart_School_Managment_System.Core.Entities.Security;
using Smart_School_Managment_System.Core.Entities.Students;
using Smart_School_Managment_System.Core.Entities.Teachers;
using Smart_School_Managment_System.Core.Entities.Timetable;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Stream = Smart_School_Managment_System.Core.Entities.Academic.Stream;

namespace Smart_School_Managment_System.Infrastructure.Data
{
    /// <summary>
    /// سياق قاعدة البيانات الرئيسي - School Database Context
    /// يستخدم Table Per Type (TPT) Inheritance
    /// يدعم Soft Delete و Optimistic Concurrency
    /// </summary>
    public class SchoolDbContext : DbContext
    {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options)
        {
        }

        #region DbSets

        // Security
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        // Academic
        public DbSet<AcademicYear> AcademicYears { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<Stream> Streams { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<Subject> Subjects { get; set; }

        // Students & Parents
        public DbSet<Student> Students { get; set; }
        public DbSet<Parent> Parents { get; set; }
        public DbSet<StudentParent> StudentParents { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        // Teachers
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<TeacherSubject> TeacherSubjects { get; set; }

        // Attendance
        public DbSet<StudentAttendance> StudentAttendances { get; set; }
        public DbSet<TeacherAttendance> TeacherAttendances { get; set; }

        // Exams
        public DbSet<ExamType> ExamTypes { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<ExamSchedule> ExamSchedules { get; set; }
        public DbSet<StudentExam> StudentExams { get; set; }
        public DbSet<ExamResult> ExamResults { get; set; }

        // Timetable
        public DbSet<Timetable> Timetables { get; set; }
        public DbSet<TimetablePeriod> TimetablePeriods { get; set; }

        // Fees
        public DbSet<FeeType> FeeTypes { get; set; }
        public DbSet<FeePlan> FeePlans { get; set; } // Added FeePlan
        public DbSet<StudentFee> StudentFees { get; set; }
        public DbSet<Payment> Payments { get; set; }

        // HR
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Salary> Salaries { get; set; }
        public DbSet<Payroll> Payrolls { get; set; }
        public DbSet<Leave> Leaves { get; set; }
        public DbSet<EmployeeAttendance> EmployeeAttendances { get; set; }

        // Library
        public DbSet<Book> Books { get; set; }
        public DbSet<BookCopy> BookCopies { get; set; }
        public DbSet<Loan> Loans { get; set; }

        // Notifications & Communication
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<NotificationRecipient> NotificationRecipients { get; set; }
        public DbSet<Message> Messages { get; set; }

        #endregion

        /// <summary>
        /// إعداد نموذج قاعدة البيانات - OnModelCreating
        /// يتم استدعاء هذه الدالة عند بناء النموذج لأول مرة
        /// تقوم بإعداد:
        /// 1. استراتيجية TPT (Table Per Type) لجميع الكيانات
        /// 2. Global Query Filter للحذف المنطقي على EntityBase فقط
        /// 3. تطبيق جميع الإعدادات من ملفات Configuration
        /// </summary>
        /// <param name="modelBuilder">أداة بناء النموذج من Entity Framework</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ═══════════════════════════════════════════════════════
            // TPT (Table Per Type) Configuration
            // استراتيجية جدول لكل نوع - كل كيان له جدول مستقل
            // المزايا:
            // - تطبيع كامل للبيانات (Full Normalization)
            // - سهولة الاستعلام عن كيان محدد
            // - دعم الوراثة بشكل طبيعي
            // ═══════════════════════════════════════════════════════

            // Base Tables - الجداول الأساسية
            modelBuilder.Entity<EntityBase>().ToTable("EntityBase");
            modelBuilder.Entity<PersonBase>().ToTable("PersonBase");

            // Security Module - وحدة الأمان
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Role>().ToTable("Roles");
            modelBuilder.Entity<UserRole>().ToTable("UserRoles");
            modelBuilder.Entity<Permission>().ToTable("Permissions");
            modelBuilder.Entity<RolePermission>().ToTable("RolePermissions");
            modelBuilder.Entity<RefreshToken>().ToTable("RefreshTokens");

            // Academic Module - الوحدة الأكاديمية
            modelBuilder.Entity<AcademicYear>().ToTable("AcademicYears");
            modelBuilder.Entity<Grade>().ToTable("Grades");
            modelBuilder.Entity<Stream>().ToTable("Classes");
            modelBuilder.Entity<Section>().ToTable("Sections");
            modelBuilder.Entity<Subject>().ToTable("Subjects");

            // Students & Parents Module - وحدة الطلاب وأولياء الأمور
            modelBuilder.Entity<Student>().ToTable("Students");
            modelBuilder.Entity<Parent>().ToTable("Parents");
            modelBuilder.Entity<StudentParent>().ToTable("StudentParents");
            modelBuilder.Entity<Enrollment>().ToTable("Enrollments");

            // ═══════════════════════════════════════════════════════
            // Student Entity Configuration - إعدادات كيان الطالب
            // ═══════════════════════════════════════════════════════
            
            // Unique Index on NationalId for data integrity
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.NationalId)
                .IsUnique()
                .HasFilter("[NationalId] IS NOT NULL") // Allow NULL values but ensure uniqueness for non-NULL
                .HasDatabaseName("IX_Students_NationalId_Unique");

            // Unique Index on AdmissionNumber
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.AdmissionNumber)
                .IsUnique()
                .HasDatabaseName("IX_Students_AdmissionNumber_Unique");

            // ═══════════════════════════════════════════════════════
            // Enrollment Entity Configuration - إعدادات كيان التسجيل
            // ═══════════════════════════════════════════════════════
            
            // Foreign Key: Student -> Enrollment (Restrict Delete)
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Foreign Key: Section -> Enrollment (Restrict Delete)
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Section)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.SectionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Foreign Key: AcademicYear -> Enrollment (Restrict Delete)
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.AcademicYear)
                .WithMany(a => a.Enrollments)
                .HasForeignKey(e => e.AcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);

            // ═══════════════════════════════════════════════════════
            // Nullable Fields Configuration - إعداد الحقول الاختيارية
            // ═══════════════════════════════════════════════════════
            
            // Parent Optional Fields
            modelBuilder.Entity<Parent>().Property(p => p.Occupation).IsRequired(false);
            modelBuilder.Entity<Parent>().Property(p => p.EmployerName).IsRequired(false);
            modelBuilder.Entity<Parent>().Property(p => p.NationalIdCopyPath).IsRequired(false);
            modelBuilder.Entity<Parent>().Property(p => p.ProofOfIncomePath).IsRequired(false);
            modelBuilder.Entity<Parent>().Property(p => p.FinancialStatus).IsRequired(false);
            
            modelBuilder.Entity<Parent>().Property(p => p.SecondName).IsRequired(false);
            modelBuilder.Entity<Parent>().Property(p => p.ThirdName).IsRequired(false);
            modelBuilder.Entity<Parent>().Property(p => p.FourthName).IsRequired(false);
            modelBuilder.Entity<Parent>().Property(p => p.Relationship).IsRequired(false);

            // PersonBase Optional Fields (Applied to all inheriting entities)
            modelBuilder.Entity<PersonBase>().Property(p => p.Gender).IsRequired(false);
            modelBuilder.Entity<PersonBase>().Property(p => p.Phone).IsRequired(false);
            modelBuilder.Entity<PersonBase>().Property(p => p.Email).IsRequired(false);
            modelBuilder.Entity<PersonBase>().Property(p => p.Address).IsRequired(false);

            // Student Optional Fields
            modelBuilder.Entity<Student>().Property(s => s.MedicalNotes).IsRequired(false);
            modelBuilder.Entity<Student>().Property(s => s.PhotoPath).IsRequired(false);
            modelBuilder.Entity<Student>().Property(s => s.BirthCertificatePath).IsRequired(false);
            modelBuilder.Entity<Student>().Property(s => s.NationalIdCopyPath).IsRequired(false);
            modelBuilder.Entity<Student>().Property(s => s.MedicalReportPath).IsRequired(false);
            modelBuilder.Entity<Student>().Property(s => s.PreviousSchoolCertPath).IsRequired(false);
            modelBuilder.Entity<Student>().Property(s => s.PhotoUrl).IsRequired(false);
            
            modelBuilder.Entity<Student>().Property(s => s.SecondName).IsRequired(false);
            modelBuilder.Entity<Student>().Property(s => s.ThirdName).IsRequired(false);
            modelBuilder.Entity<Student>().Property(s => s.FourthName).IsRequired(false);

            // Unique Filtered Index: One Active Enrollment per Student per Year
            // يمنع وجود أكثر من تسجيل نشط للطالب في نفس السنة
            modelBuilder.Entity<Enrollment>()
                .HasIndex(e => new { e.StudentId, e.AcademicYearId, e.Status })
                .HasFilter("[Status] = 1") // EnrollmentStatus.Active = 1
                .IsUnique()
                .HasDatabaseName("IX_Enrollment_Student_Year_Active_Unique");

            // Index for performance: Query enrollments by section
            modelBuilder.Entity<Enrollment>()
                .HasIndex(e => new { e.SectionId, e.Status })
                .HasDatabaseName("IX_Enrollment_Section_Status");

            // Teachers Module - وحدة المعلمين
            modelBuilder.Entity<Teacher>().ToTable("Teachers");
            modelBuilder.Entity<TeacherSubject>().ToTable("TeacherSubjects");

            // Attendance Module - وحدة الحضور والغياب
            modelBuilder.Entity<StudentAttendance>().ToTable("StudentAttendances");
            modelBuilder.Entity<TeacherAttendance>().ToTable("TeacherAttendances");

            // Exams Module - وحدة الامتحانات
            modelBuilder.Entity<ExamType>().ToTable("ExamTypes");
            modelBuilder.Entity<Exam>().ToTable("Exams");
            modelBuilder.Entity<ExamSchedule>().ToTable("ExamSchedules");
            modelBuilder.Entity<StudentExam>().ToTable("StudentExams");
            modelBuilder.Entity<ExamResult>().ToTable("ExamResults");

            // Timetable Module - وحدة الجدول الدراسي
            modelBuilder.Entity<Timetable>().ToTable("Timetables");
            modelBuilder.Entity<TimetablePeriod>().ToTable("TimetablePeriods");

            // Fees Module - وحدة الرسوم المالية
            modelBuilder.Entity<FeeType>().ToTable("FeeTypes");
            modelBuilder.Entity<FeePlan>().ToTable("FeePlans"); // Added FeePlan Table
            modelBuilder.Entity<StudentFee>().ToTable("StudentFees");
            modelBuilder.Entity<Payment>().ToTable("Payments");

            // HR Module - وحدة الموارد البشرية
            modelBuilder.Entity<Employee>().ToTable("Employees");
            modelBuilder.Entity<Department>().ToTable("Departments");
            modelBuilder.Entity<Salary>().ToTable("Salaries");
            modelBuilder.Entity<Payroll>().ToTable("Payrolls");

            // Library Module - وحدة المكتبة
            modelBuilder.Entity<Book>().ToTable("Books");
            modelBuilder.Entity<BookCopy>().ToTable("BookCopies");
            modelBuilder.Entity<Loan>().ToTable("Loans");

            // Notifications Module - وحدة الإشعارات
            modelBuilder.Entity<Notification>().ToTable("Notifications");
            modelBuilder.Entity<NotificationRecipient>().ToTable("NotificationRecipients");

            // ═══════════════════════════════════════════════════════
            // Global Query Filter (Soft Delete)
            // فلتر استعلام عام للحذف المنطقي
            // 
            // ملاحظة مهمة جداً:
            // في استراتيجية TPT، يجب تطبيق الفلتر على Root Entity فقط
            // وليس على جميع الكيانات الموروثة
            // 
            // السبب:
            // EF Core يقوم تلقائياً بتطبيق الفلتر على جميع الكيانات
            // الموروثة من EntityBase عند الاستعلام
            // 
            // الفائدة:
            // - جميع الاستعلامات ستتجاهل السجلات المحذوفة تلقائياً
            // - لا حاجة لإضافة Where(x => !x.IsDeleted) في كل استعلام
            // - يمكن تجاوز الفلتر باستخدام IgnoreQueryFilters()
            // ═══════════════════════════════════════════════════════

            modelBuilder.Entity<EntityBase>()
                .HasQueryFilter(e => !e.IsDeleted);

            // ═══════════════════════════════════════════════════════
            // Cascade Delete Configuration
            // إعداد سلوك الحذف التلقائي (Cascade Delete)
            // 
            // المشكلة:
            // SQL Server Error 1785 - Multiple Cascade Paths
            // يحدث عندما يكون هناك أكثر من مسار لحذف سجل واحد
            // 
            // مثال على المشكلة:
            // BookCopy يرث من EntityBase ويرتبط بـ Book
            // عند حذف Book، قد يحاول SQL Server حذف BookCopy عبر مسارين:
            // 1. من خلال العلاقة المباشرة (Book -> BookCopy)
            // 2. من خلال الوراثة (EntityBase -> BookCopy)
            // 
            // الحل:
            // استخدام DeleteBehavior.Restrict بدلاً من Cascade
            // هذا يمنع الحذف التلقائي ويتطلب حذف يدوي من الكود
            // 
            // لماذا Restrict أفضل في الأنظمة الاحترافية؟
            // 1. التحكم الكامل: نحن نستخدم Soft Delete (IsDeleted)
            //    لذلك لا نحتاج للحذف الفعلي من قاعدة البيانات
            // 2. الأمان: منع الحذف العرضي للبيانات المرتبطة
            // 3. Audit Trail: الحفاظ على سجل كامل لجميع العمليات
            // 4. Data Integrity: ضمان سلامة البيانات والعلاقات
            // 5. Business Logic: تطبيق منطق العمل في الكود وليس في قاعدة البيانات
            // ═══════════════════════════════════════════════════════

            // تعطيل Cascade Delete على جميع العلاقات الأجنبية
            foreach (var relationship in modelBuilder.Model.GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // ═══════════════════════════════════════════════════════
            // Apply Configurations
            // تطبيق إعدادات العلاقات من ملفات Configuration
            // 
            // يتم البحث عن جميع الكلاسات التي تنفذ IEntityTypeConfiguration
            // وتطبيقها تلقائياً على النموذج
            // 
            // الفائدة:
            // - فصل إعدادات كل كيان في ملف مستقل
            // - سهولة الصيانة والتنظيم
            // - تجنب ازدحام ملف DbContext
            // ═══════════════════════════════════════════════════════

            //modelBuilder.ApplyConfigurationsFromAssembly(typeof(SchoolDbContext).Assembly);
        }

        /// <summary>
        /// حفظ التغييرات بشكل غير متزامن مع تحديث حقول Audit تلقائياً
        /// 
        /// آلية العمل:
        /// 1. استدعاء UpdateAuditFields() لتحديث حقول CreatedAt و UpdatedAt
        /// 2. تحويل الحذف الفعلي إلى حذف منطقي (Soft Delete)
        /// 3. حفظ التغييرات في قاعدة البيانات
        /// 
        /// الفائدة:
        /// - تحديث تلقائي لحقول التدقيق دون الحاجة لكتابة كود يدوي
        /// - ضمان تسجيل تاريخ الإنشاء والتعديل لكل عملية
        /// - تطبيق Soft Delete تلقائياً على جميع عمليات الحذف
        /// </summary>
        /// <param name="cancellationToken">رمز الإلغاء للعملية غير المتزامنة</param>
        /// <returns>عدد السجلات المتأثرة</returns>
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateAuditFields();
            return base.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// حفظ التغييرات بشكل متزامن مع تحديث حقول Audit تلقائياً
        /// 
        /// ملاحظة:
        /// يُفضل استخدام SaveChangesAsync في التطبيقات الحديثة
        /// هذه الدالة موجودة للتوافق مع الكود القديم
        /// </summary>
        /// <returns>عدد السجلات المتأثرة</returns>
        public override int SaveChanges()
        {
            UpdateAuditFields();
            return base.SaveChanges();
        }

        /// <summary>
        /// تحديث حقول التدقيق (Audit Fields) تلقائياً
        /// 
        /// آلية العمل:
        /// 1. الحصول على جميع الكيانات المتتبعة من نوع EntityBase
        /// 2. فحص حالة كل كيان (Added, Modified, Deleted)
        /// 3. تطبيق التحديثات المناسبة حسب الحالة:
        /// 
        ///    - Added (إضافة جديدة):
        ///      * تعيين CreatedAt = الوقت الحالي
        ///      * تعيين IsActive = true
        ///      * تعيين IsDeleted = false
        /// 
        ///    - Modified (تعديل):
        ///      * تعيين UpdatedAt = الوقت الحالي
        /// 
        ///    - Deleted (حذف):
        ///      * تحويل الحالة إلى Modified بدلاً من Deleted
        ///      * تعيين IsDeleted = true (حذف منطقي)
        ///      * تعيين UpdatedAt = الوقت الحالي
        /// 
        /// الفائدة:
        /// - تتبع كامل لتاريخ إنشاء وتعديل كل سجل
        /// - الحفاظ على البيانات المحذوفة في قاعدة البيانات
        /// - إمكانية استرجاع البيانات المحذوفة لاحقاً
        /// - تدقيق كامل لجميع العمليات (Audit Trail)
        /// </summary>
        private void UpdateAuditFields()
        {
            // الحصول على جميع الكيانات المتتبعة من نوع EntityBase
            var entries = ChangeTracker.Entries<EntityBase>();

            foreach (var entry in entries)
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        // سجل جديد: تعيين تاريخ الإنشاء والقيم الافتراضية
                        entry.Entity.CreatedAt = DateTime.UtcNow;
                        entry.Entity.IsActive = true;
                        entry.Entity.IsDeleted = false;
                        break;

                    case EntityState.Modified:
                        // سجل معدّل: تحديث تاريخ التعديل فقط
                        entry.Entity.UpdatedAt = DateTime.UtcNow;
                        break;

                    case EntityState.Deleted:
                        // حذف منطقي: تحويل الحذف الفعلي إلى تعديل مع تعليم السجل كمحذوف
                        // السجل لن يُحذف فعلياً من قاعدة البيانات
                        entry.State = EntityState.Modified;
                        entry.Entity.IsDeleted = true;
                        entry.Entity.UpdatedAt = DateTime.UtcNow;
                        break;
                }
            }
        }
    }
}

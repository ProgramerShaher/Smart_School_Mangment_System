using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Smart_School_Managment_System.Application.Interfaces;
using Smart_School_Managment_System.Core.Entities.Academic;
using Smart_School_Managment_System.Core.Entities.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Stream = Smart_School_Managment_System.Core.Entities.Academic.Stream;

namespace Smart_School_Managment_System.Infrastructure.Data
{
    /// <summary>
    /// خدمة تهيئة قاعدة البيانات - Database Seeder
    /// تقوم بإنشاء بيانات أولية (Seed Data) عند تشغيل النظام لأول مرة
    /// تشمل: الأدوار، الصلاحيات، ومستخدم SuperAdmin
    /// </summary>
    public class DbSeeder
    {
        private readonly SchoolDbContext _context;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ILogger<DbSeeder> _logger;

        public DbSeeder(SchoolDbContext context, IPasswordHasher passwordHasher, ILogger<DbSeeder> logger)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        /// <summary>
        /// بدء عملية التهيئة
        /// </summary>
        public async Task SeedAsync()
        {
            try
            {
                _logger.LogInformation("🚀 بدء تهيئة قاعدة البيانات...");

                // 1. تهيئة الأدوار
                await SeedRolesAsync();

                // 2. تهيئة الصلاحيات
                await SeedPermissionsAsync();

                // 3. تهيئة مستخدم SuperAdmin
                await SeedSuperAdminUserAsync();

                // 4. تهيئة مستخدم AcademicManager
                await SeedAcademicManagerUserAsync();

                // 5. ربط SuperAdmin بجميع الصلاحيات
                await SeedSuperAdminPermissionsAsync();

                // 6. ربط AcademicManager بصلاحيات الوحدة الأكاديمية
                await SeedAcademicManagerPermissionsAsync();

                // 7. تهيئة البيانات الأكاديمية التجريبية
                await SeedAcademicDataAsync();

                _logger.LogInformation("✅ تم تهيئة قاعدة البيانات بنجاح");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ حدث خطأ غير متوقع أثناء تهيئة قاعدة البيانات");
                throw;
            }
        }

        /// <summary>
        /// إنشاء الأدوار الأساسية في النظام
        /// </summary>
        private async Task SeedRolesAsync()
        {
            // التحقق من وجود أي أدوار مسبقاً لتجنب التكرار
            if (await _context.Roles.AnyAsync())
            {
                _logger.LogInformation("skipped: الأدوار موجودة بالفعل.");
                return;
            }

            var roles = new List<Role>
            {
                new Role { Name = "SuperAdmin", NormalizedName = "SUPERADMIN", Description = "مدير النظام - صلاحيات كاملة", IsActive = true, CreatedAt = DateTime.UtcNow },
                new Role { Name = "AcademicManager", NormalizedName = "ACADEMICMANAGER", Description = "مدير أكاديمي - إدارة الجداول والمواد", IsActive = true, CreatedAt = DateTime.UtcNow },
                new Role { Name = "Teacher", NormalizedName = "TEACHER", Description = "معلم - صلاحيات محدودة للفصول والمواد", IsActive = true, CreatedAt = DateTime.UtcNow },
                new Role { Name = "Student", NormalizedName = "STUDENT", Description = "طالب - صلاحيات العرض فقط", IsActive = true, CreatedAt = DateTime.UtcNow }
            };

            await _context.Roles.AddRangeAsync(roles);
            await _context.SaveChangesAsync();
            _logger.LogInformation($"✅ تم إضافة {roles.Count} أدوار للنظام.");
        }

        /// <summary>
        /// إنشاء الصلاحيات موزعة حسب الوحدات
        /// </summary>
        private async Task SeedPermissionsAsync()
        {
            if (await _context.Permissions.AnyAsync())
            {
                _logger.LogInformation("skipped: الصلاحيات موجودة بالفعل.");
                return;
            }

            var permissions = new List<Permission>();
            var now = DateTime.UtcNow;

            // 1. وحدة الطلاب (Student Module)
            permissions.AddRange(new[]
            {
                new Permission { Module = "Students", Name = "Student.View", NormalizedName = "STUDENT.VIEW", Description = "عرض بيانات الطلاب", IsActive = true, CreatedAt = now },
                new Permission { Module = "Students", Name = "Student.Create", NormalizedName = "STUDENT.CREATE", Description = "إضافة طالب جديد", IsActive = true, CreatedAt = now },
                new Permission { Module = "Students", Name = "Student.Update", NormalizedName = "STUDENT.UPDATE", Description = "تعديل بيانات طالب", IsActive = true, CreatedAt = now },
                new Permission { Module = "Students", Name = "Student.Delete", NormalizedName = "STUDENT.DELETE", Description = "حذف طالب", IsActive = true, CreatedAt = now },
                new Permission { Module = "Students", Name = "Student.Attendance", NormalizedName = "STUDENT.ATTENDANCE", Description = "إدارة حضور الطلاب", IsActive = true, CreatedAt = now },
            });

            // 2. وحدة الإدارة الأكاديمية (Academic Management Module)
            permissions.AddRange(new[]
            {
                new Permission { Module = "Academic", Name = "Academic.Year.Manage", NormalizedName = "ACADEMIC.YEAR.MANAGE", Description = "إدارة السنوات الدراسية", IsActive = true, CreatedAt = now },
                new Permission { Module = "Academic", Name = "Academic.Class.Manage", NormalizedName = "ACADEMIC.CLASS.MANAGE", Description = "إدارة الفصول الدراسية", IsActive = true, CreatedAt = now },
                new Permission { Module = "Academic", Name = "Academic.Subject.Manage", NormalizedName = "ACADEMIC.SUBJECT.MANAGE", Description = "إدارة المواد الدراسية", IsActive = true, CreatedAt = now },
                new Permission { Module = "Academic", Name = "Academic.Timetable.Manage", NormalizedName = "ACADEMIC.TIMETABLE.MANAGE", Description = "إدارة الجداول الدراسية", IsActive = true, CreatedAt = now },
            });

            // 3. وحدة الحماية (Security Module)
            permissions.AddRange(new[]
            {
                new Permission { Module = "Security", Name = "Security.Users.Manage", NormalizedName = "SECURITY.USERS.MANAGE", Description = "إدارة المستخدمين", IsActive = true, CreatedAt = now },
                new Permission { Module = "Security", Name = "Security.Roles.Manage", NormalizedName = "SECURITY.ROLES.MANAGE", Description = "إدارة الأدوار والصلاحيات", IsActive = true, CreatedAt = now },
            });

            await _context.Permissions.AddRangeAsync(permissions);
            await _context.SaveChangesAsync();
            _logger.LogInformation($"✅ تم إضافة {permissions.Count} صلاحية للنظام.");
        }

        /// <summary>
        /// إنشاء مستخدم SuperAdmin
        /// </summary>
        private async Task SeedSuperAdminUserAsync()
        {
            // التحقق من وجود المستخدم مسبقاً
            if (await _context.Users.AnyAsync(u => u.NormalizedUsername == "SUPER_ADMIN"))
            {
                _logger.LogInformation("skipped: مستخدم SuperAdmin موجود بالفعل.");
                return;
            }

            // تشفير كلمة المرور باستخدام IPasswordHasher
            // Password: Admin@123
            _passwordHasher.CreatePasswordHash("Admin@123", out byte[] passwordHash, out byte[] passwordSalt);

            var superAdmin = new User
            {
                Username = "super_admin",
                NormalizedUsername = "SUPER_ADMIN",
                Email = "admin@school.com",
                NormalizedEmail = "ADMIN@SCHOOL.COM",
                PasswordHash = Convert.ToBase64String(passwordHash),
                PasswordSalt = Convert.ToBase64String(passwordSalt),
                IsActive = true,
                IsLocked = false,
                FailedLoginAttempts = 0,
                CreatedAt = DateTime.UtcNow,
                Phone = "0000000000"
            };

            await _context.Users.AddAsync(superAdmin);
            await _context.SaveChangesAsync();

            // ربط المستخدم بدور SuperAdmin
            var superAdminRole = await _context.Roles.FirstOrDefaultAsync(r => r.NormalizedName == "SUPERADMIN");
            if (superAdminRole != null)
            {
                var userRole = new UserRole
                {
                    UserId = superAdmin.Id,
                    RoleId = superAdminRole.Id,
                    AssignedDate = DateTime.UtcNow,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                await _context.UserRoles.AddAsync(userRole);
                await _context.SaveChangesAsync();
            }

            _logger.LogInformation("✅ تم إنشاء حساب SuperAdmin بنجاح.");
        }

        /// <summary>
        /// منح SuperAdmin جميع الصلاحيات المتوفرة
        /// </summary>
        private async Task SeedSuperAdminPermissionsAsync()
        {
            var superAdminRole = await _context.Roles.FirstOrDefaultAsync(r => r.NormalizedName == "SUPERADMIN");
            if (superAdminRole == null) return;

            // التحقق مما إذا كانت هناك صلاحيات مرتبطة مسبقاً
            bool hasPermissions = await _context.RolePermissions.AnyAsync(rp => rp.RoleId == superAdminRole.Id);
            if (hasPermissions)
            {
                _logger.LogInformation("skipped: صلاحيات SuperAdmin مهيأة مسبقاً.");
                return;
            }

            var allPermissions = await _context.Permissions.ToListAsync();
            var rolePermissions = allPermissions.Select(p => new RolePermission
            {
                RoleId = superAdminRole.Id,
                PermissionId = p.Id,
                IsActive = true,
                GrantedDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            }).ToList();

            await _context.RolePermissions.AddRangeAsync(rolePermissions);
            await _context.SaveChangesAsync();
            _logger.LogInformation($"✅ تم منح {rolePermissions.Count} صلاحية لدور SuperAdmin.");
        }

        /// <summary>
        /// إنشاء مستخدم AcademicManager
        /// </summary>
        private async Task SeedAcademicManagerUserAsync()
        {
            // التحقق من وجود المستخدم مسبقاً
            if (await _context.Users.AnyAsync(u => u.NormalizedUsername == "ACADEMIC_MANAGER"))
            {
                _logger.LogInformation("skipped: مستخدم AcademicManager موجود بالفعل.");
                return;
            }

            // تشفير كلمة المرور
            // Password: Academic@123
            _passwordHasher.CreatePasswordHash("Academic@123", out byte[] passwordHash, out byte[] passwordSalt);

            var academicManager = new User
            {
                Username = "academic_manager",
                NormalizedUsername = "ACADEMIC_MANAGER",
                Email = "academic@school.com",
                NormalizedEmail = "ACADEMIC@SCHOOL.COM",
                PasswordHash = Convert.ToBase64String(passwordHash),
                PasswordSalt = Convert.ToBase64String(passwordSalt),
                IsActive = true,
                IsLocked = false,
                FailedLoginAttempts = 0,
                CreatedAt = DateTime.UtcNow,
                Phone = "1111111111"
            };

            await _context.Users.AddAsync(academicManager);
            await _context.SaveChangesAsync();

            // ربط المستخدم بدور AcademicManager
            var academicManagerRole = await _context.Roles.FirstOrDefaultAsync(r => r.NormalizedName == "ACADEMICMANAGER");
            if (academicManagerRole != null)
            {
                var userRole = new UserRole
                {
                    UserId = academicManager.Id,
                    RoleId = academicManagerRole.Id,
                    AssignedDate = DateTime.UtcNow,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                await _context.UserRoles.AddAsync(userRole);
                await _context.SaveChangesAsync();
            }

            _logger.LogInformation("✅ تم إنشاء حساب AcademicManager بنجاح.");
        }

        /// <summary>
        /// منح AcademicManager صلاحيات الوحدة الأكاديمية
        /// </summary>
        private async Task SeedAcademicManagerPermissionsAsync()
        {
            var academicManagerRole = await _context.Roles.FirstOrDefaultAsync(r => r.NormalizedName == "ACADEMICMANAGER");
            if (academicManagerRole == null) return;

            // التحقق مما إذا كانت هناك صلاحيات مرتبطة مسبقاً
            bool hasPermissions = await _context.RolePermissions.AnyAsync(rp => rp.RoleId == academicManagerRole.Id);
            if (hasPermissions)
            {
                _logger.LogInformation("skipped: صلاحيات AcademicManager مهيأة مسبقاً.");
                return;
            }

            // منح صلاحيات الوحدة الأكاديمية فقط
            var academicPermissions = await _context.Permissions
                .Where(p => p.Module == "Academic")
                .ToListAsync();

            var rolePermissions = academicPermissions.Select(p => new RolePermission
            {
                RoleId = academicManagerRole.Id,
                PermissionId = p.Id,
                IsActive = true,
                GrantedDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            }).ToList();

            await _context.RolePermissions.AddRangeAsync(rolePermissions);
            await _context.SaveChangesAsync();
            _logger.LogInformation($"✅ تم منح {rolePermissions.Count} صلاحية أكاديمية لدور AcademicManager.");
        }

        /// <summary>
        /// تهيئة البيانات الأكاديمية التجريبية
        /// </summary>
        private async Task SeedAcademicDataAsync()
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                // 1. Academic Years
                if (!await _context.Set<AcademicYear>().AnyAsync())
                {
                    var academicYears = new List<AcademicYear>
                    {
                        new AcademicYear
                        {
                            YearName = "2024-2025",
                            StartDate = new DateTime(2024, 9, 1),
                            EndDate = new DateTime(2025, 6, 30),
                            IsCurrent = true,
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow
                        },
                        new AcademicYear
                        {
                            YearName = "2025-2026",
                            StartDate = new DateTime(2025, 9, 1),
                            EndDate = new DateTime(2026, 6, 30),
                            IsCurrent = false,
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow
                        }
                    };
                    await _context.Set<AcademicYear>().AddRangeAsync(academicYears);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation($"✅ تم إضافة {academicYears.Count} سنة دراسية.");
                }

                // 2. Grades (Levels)
                if (!await _context.Set<Grade>().AnyAsync())
                {
                    var grades = new List<Grade>
                    {
                        new Grade { GradeName = "الصف الأول الابتدائي", GradeLevel = 1, Description = "المرحلة الابتدائية", IsActive = true, CreatedAt = DateTime.UtcNow },
                        new Grade { GradeName = "الصف الثاني الابتدائي", GradeLevel = 2, Description = "المرحلة الابتدائية", IsActive = true, CreatedAt = DateTime.UtcNow },
                        new Grade { GradeName = "الصف الثالث الابتدائي", GradeLevel = 3, Description = "المرحلة الابتدائية", IsActive = true, CreatedAt = DateTime.UtcNow },
                        new Grade { GradeName = "الصف الرابع الاعدادي", GradeLevel = 4, Description = "المرحلة المتوسطة", IsActive = true, CreatedAt = DateTime.UtcNow },
                        new Grade { GradeName = "الصف الخامس الاعدادي", GradeLevel = 5, Description = "المرحلة المتوسطة", IsActive = true, CreatedAt = DateTime.UtcNow },
                        new Grade { GradeName = "الصف السادس الاعدادي", GradeLevel = 6, Description = "المرحلة المتوسطة", IsActive = true, CreatedAt = DateTime.UtcNow },
						new Grade { GradeName = "الصف السابع الاعدادي", GradeLevel = 7, Description = "المرحلة الثانوية", IsActive = true, CreatedAt = DateTime.UtcNow },
                        new Grade { GradeName = "الصف الثامن الاعدادي", GradeLevel = 8, Description = "المرحلة الثانوية", IsActive = true, CreatedAt = DateTime.UtcNow },
                        new Grade { GradeName = "الصف التاسع الاعدادي", GradeLevel = 9, Description = "المرحلة الثانوية", IsActive = true, CreatedAt = DateTime.UtcNow },
						new Grade { GradeName = "الصف الاول الثانوي", GradeLevel = 7, Description = "المرحلة الثانوية", IsActive = true, CreatedAt = DateTime.UtcNow },
						new Grade { GradeName = "الصف الثاني الثانوي", GradeLevel = 8, Description = "المرحلة الثانوية", IsActive = true, CreatedAt = DateTime.UtcNow },
						new Grade { GradeName = "الصف الثالث الثانوي", GradeLevel = 9, Description = "المرحلة الثانوية", IsActive = true, CreatedAt = DateTime.UtcNow }
					};
                    await _context.Set<Grade>().AddRangeAsync(grades);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation($"✅ تم إضافة {grades.Count} مرحلة دراسية.");
                }

				// 3. Classes
				if (!await _context.Set<Stream>().AnyAsync())
				{
					var secondaryGrades = await _context.Set<Grade>()
						.Where(g => g.GradeLevel >= 10)
						.ToListAsync();

					var streams = new List<Stream>();

					foreach (var grade in secondaryGrades)
					{
						streams.Add(new Stream
						{
							StreamName = "علمي",
							StreamCode = "SCI",
							GradeId = grade.Id,
							IsActive = true,
							CreatedAt = DateTime.UtcNow
						});

						streams.Add(new Stream
						{
							StreamName = "أدبي",
							StreamCode = "LIT",
							GradeId = grade.Id,
							IsActive = true,
							CreatedAt = DateTime.UtcNow
						});
					}

					await _context.Set<Stream>().AddRangeAsync(streams);
					await _context.SaveChangesAsync();
				}
				// 4. Subjects
				if (!await _context.Set<Subject>().AnyAsync())
                {
                    var subjects = new List<Subject>
                    {
                        new Subject { SubjectName = "الرياضيات", SubjectCode = "MATH101", Credits = 4, Description = "مادة الرياضيات", IsOptional = false, IsActive = true, CreatedAt = DateTime.UtcNow },
                        new Subject { SubjectName = "اللغة العربية", SubjectCode = "ARAB101", Credits = 5, Description = "مادة اللغة العربية", IsOptional = false, IsActive = true, CreatedAt = DateTime.UtcNow },
                        new Subject { SubjectName = "العلوم", SubjectCode = "SCI101", Credits = 3, Description = "مادة العلوم", IsOptional = false, IsActive = true, CreatedAt = DateTime.UtcNow },
                        new Subject { SubjectName = "اللغة الإنجليزية", SubjectCode = "ENG101", Credits = 3, Description = "مادة اللغة الإنجليزية", IsOptional = false, IsActive = true, CreatedAt = DateTime.UtcNow },
                        new Subject { SubjectName = "التاريخ", SubjectCode = "HIST101", Credits = 2, Description = "مادة التاريخ", IsOptional = true, IsActive = true, CreatedAt = DateTime.UtcNow },
                        new Subject { SubjectName = "الحاسوب", SubjectCode = "CS101", Credits = 2, Description = "مادة الحاسوب", IsOptional = true, IsActive = true, CreatedAt = DateTime.UtcNow }
                    };
                    await _context.Set<Subject>().AddRangeAsync(subjects);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation($"✅ تم إضافة {subjects.Count} مادة دراسية.");
                }

                // Note: Timetable entities need to be created first in Core.Entities.Academic
                // TODO: Add Timetable and TimetablePeriod entities, then uncomment seeding

                await transaction.CommitAsync();
                _logger.LogInformation("✅ تم تهيئة جميع البيانات الأكاديمية التجريبية بنجاح.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "❌ حدث خطأ أثناء تهيئة البيانات الأكاديمية.");
                throw;
            }
        }
    }
}

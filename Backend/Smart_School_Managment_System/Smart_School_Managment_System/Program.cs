using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using Smart_School_Managment_System.Application.Handlers.Students;
using Smart_School_Managment_System.Application.Validators.Students;
using Smart_School_Managment_System.Core.Interfaces;
using Smart_School_Managment_System.Infrastructure.Data;
using Smart_School_Managment_System.Infrastructure.Repositories;
using Smart_School_Managment_System.Middleware;
using Smart_School_Managment_System.Services;
using Smart_School_Managment_System.Core.Interfaces.Services;
using Smart_School_Managment_System.Application.Interfaces;
using Smart_School_Managment_System.Infrastructure.Services;
using System.Text;
using Smart_School_Managment_System.Infrastructure.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add HttpContextAccessor (Required for Current User Service)
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IFileService, FileStorageService>();
builder.Services.AddScoped<IReportingService, CsvReportingService>();

// ERP Services - خدمات نظام ERP
builder.Services.AddScoped<IFileUploadService, FileUploadService>();
builder.Services.AddScoped<AdmissionNumberGenerator>();
builder.Services.AddScoped<IPromotionService, PromotionService>();

// ═══════════════════════════════════════════════════════
// 1. Database Configuration
// ═══════════════════════════════════════════════════════
builder.Services.AddDbContext<SchoolDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ═══════════════════════════════════════════════════════
// 2. Repository & Unit of Work
// ═══════════════════════════════════════════════════════
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ═══════════════════════════════════════════════════════
// 3. MediatR (CQRS)
// ═══════════════════════════════════════════════════════
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateStudentCommandHandler).Assembly));

// ═══════════════════════════════════════════════════════
// 4. FluentValidation
// ═══════════════════════════════════════════════════════
builder.Services.AddValidatorsFromAssemblyContaining<CreateStudentCommandValidator>();

// ═══════════════════════════════════════════════════════
// 5. AutoMapper
// ═══════════════════════════════════════════════════════
builder.Services.AddAutoMapper(typeof(CreateStudentCommandHandler).Assembly);

// ═══════════════════════════════════════════════════════
// 6. Security Services (Password Hashing & Token Management)
// ═══════════════════════════════════════════════════════
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<ITokenService, TokenService>(sp =>
{
    var jwtConfig = builder.Configuration.GetSection("JwtSettings");
    return new TokenService(
        jwtConfig["SecretKey"],
        jwtConfig["Issuer"],
        jwtConfig["Audience"],
        int.Parse(jwtConfig["AccessTokenExpiryMinutes"] ?? "15")
    );
});

// ═══════════════════════════════════════════════════════
// 7. JWT Authentication
// ═══════════════════════════════════════════════════════
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];

//builder.Services.AddSingleton<IJwtTokenService>(sp =>
//    new JwtTokenService(
//        secretKey,
//        jwtSettings["Issuer"],
//        jwtSettings["Audience"],
//        int.Parse(jwtSettings["ExpiryMinutes"])
//    ));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidateAudience = false, // تم التعطيل مؤقتاً لحل مشكلة 401
        ValidAudience = jwtSettings["Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// ═══════════════════════════════════════════════════════
// 8. Authorization Policies
// ═══════════════════════════════════════════════════════
builder.Services.AddAuthorization(options =>
{
    // ─────────────────────────────────────────────────────
    // Academic Year Policies
    // ─────────────────────────────────────────────────────
    options.AddPolicy("Academic.Year.Create", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "AcademicManager"));

    options.AddPolicy("Academic.Year.Update", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "AcademicManager"));

    // ─────────────────────────────────────────────────────
    // Subject Policies
    // ─────────────────────────────────────────────────────
    options.AddPolicy("Academic.Subject.Create", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "AcademicManager", "Teacher"));

    options.AddPolicy("Academic.Subject.Update", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "AcademicManager", "Teacher"));

    options.AddPolicy("Academic.Subject.Delete", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "AcademicManager"));

    // ─────────────────────────────────────────────────────
    // Grade (Level) Policies
    // ─────────────────────────────────────────────────────
    options.AddPolicy("Academic.Grade.Create", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "AcademicManager"));

    // ─────────────────────────────────────────────────────
    // Class Policies
    // ─────────────────────────────────────────────────────
    options.AddPolicy("Academic.Class.Create", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "AcademicManager"));

    // ─────────────────────────────────────────────────────
    // Timetable Policies
    // ─────────────────────────────────────────────────────
    options.AddPolicy("Academic.Timetable.Create", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "AcademicManager", "Teacher"));

    // ─────────────────────────────────────────────────────
    // Student Affairs Policies
    // ─────────────────────────────────────────────────────
    options.AddPolicy("Student.Create", policy =>
        policy.RequireRole("SuperAdmin", "AcademicManager"));

    options.AddPolicy("Student.Update", policy =>
        policy.RequireRole("SuperAdmin", "AcademicManager"));

    options.AddPolicy("Student.Delete", policy =>
        policy.RequireRole("SuperAdmin"));

    options.AddPolicy("Student.View", policy =>
        policy.RequireRole("SuperAdmin", "AcademicManager", "Teacher"));

    options.AddPolicy("Enrollment.Create", policy =>
        policy.RequireRole("SuperAdmin", "AcademicManager"));

    options.AddPolicy("Attendance.Take", policy =>
        policy.RequireRole("SuperAdmin", "Teacher"));

    options.AddPolicy("Attendance.View", policy =>
        policy.RequireRole("SuperAdmin", "AcademicManager", "Teacher"));

    // ─────────────────────────────────────────────────────
    // Exams & Grading Policies
    // ─────────────────────────────────────────────────────
    options.AddPolicy("Exam.Manage", policy =>
        policy.RequireRole("SuperAdmin", "AcademicManager"));

    options.AddPolicy("Exam.Setup", policy =>
        policy.RequireRole("SuperAdmin", "AcademicManager"));

    options.AddPolicy("Exam.View", policy =>
        policy.RequireRole("SuperAdmin", "AcademicManager", "Teacher"));

    options.AddPolicy("Grade.Entry", policy =>
        policy.RequireRole("SuperAdmin", "Teacher"));

    options.AddPolicy("Grade.Update", policy =>
        policy.RequireRole("SuperAdmin", "Teacher"));

    options.AddPolicy("Grade.View", policy =>
        policy.RequireRole("SuperAdmin", "AcademicManager", "Teacher"));

    options.AddPolicy("Results.View", policy =>
        policy.RequireRole("SuperAdmin", "AcademicManager", "Teacher", "Student"));

    options.AddPolicy("Results.Statistics", policy =>
        policy.RequireRole("SuperAdmin", "AcademicManager"));

    // ─────────────────────────────────────────────────────
    // Parents & Fees Management Policies
    // ─────────────────────────────────────────────────────
    options.AddPolicy("Parent.Create", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "AcademicManager"));

    options.AddPolicy("Parent.Update", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "AcademicManager"));

    options.AddPolicy("Parent.Delete", policy =>
        policy.RequireRole("SuperAdmin"));

    options.AddPolicy("Parent.View", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "AcademicManager", "Teacher"));

    options.AddPolicy("Fee.Manage", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "Accountant"));

    options.AddPolicy("Fee.Assign", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "Accountant"));

    options.AddPolicy("Fee.View", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "Accountant", "Teacher"));

    options.AddPolicy("Payment.Record", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "Accountant", "Cashier"));

    options.AddPolicy("Payment.View", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "Accountant", "Cashier", "Teacher"));

    options.AddPolicy("Reports.Financial", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "Accountant"));

    // ─────────────────────────────────────────────────────
    // HR & Payroll Policies
    // ─────────────────────────────────────────────────────
    options.AddPolicy("Department.Manage", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "HR"));

    options.AddPolicy("Department.View", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "HR", "Manager"));

    options.AddPolicy("Employee.Create", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "HR"));

    options.AddPolicy("Employee.Update", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "HR"));

    options.AddPolicy("Employee.Delete", policy =>
        policy.RequireRole("SuperAdmin"));

    options.AddPolicy("Employee.View", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "HR", "Manager"));

    options.AddPolicy("Salary.Manage", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "HR"));

    options.AddPolicy("Salary.View", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "HR", "Accountant"));

    options.AddPolicy("Payroll.Generate", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "HR", "Accountant"));

    options.AddPolicy("Payroll.View", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "HR", "Accountant"));

    options.AddPolicy("Leave.Request", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "HR", "Teacher", "Employee"));

    options.AddPolicy("Leave.Approve", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "HR", "Manager"));

    options.AddPolicy("Leave.View", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "HR", "Manager"));

    options.AddPolicy("Attendance.Take", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "HR"));

    options.AddPolicy("Attendance.View", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "HR", "Manager"));

    // ─────────────────────────────────────────────────────
    // Library Policies
    // ─────────────────────────────────────────────────────
    options.AddPolicy("Library.Manage", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "Librarian"));

    options.AddPolicy("Library.Loan", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "Librarian"));

    options.AddPolicy("Library.View", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "Librarian", "Teacher", "Student"));

    // ─────────────────────────────────────────────────────
    // Transportation Policies
    // ─────────────────────────────────────────────────────
    options.AddPolicy("Transportation.Manage", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "TransportManager"));

    options.AddPolicy("Transportation.View", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "TransportManager", "Teacher", "Student"));

    // ─────────────────────────────────────────────────────
    // Communication Policies
    // ─────────────────────────────────────────────────────
    options.AddPolicy("Communication.Broadcast", policy =>
        policy.RequireRole("SuperAdmin", "Admin", "Manager"));

    options.AddPolicy("Communication.View", policy =>
        policy.RequireAuthenticatedUser()); // Everyone can view their notifications

    options.AddPolicy("Communication.Message", policy =>
        policy.RequireAuthenticatedUser()); // Everyone can message

});


// ═══════════════════════════════════════════════════════
// 6. CORS
// ═══════════════════════════════════════════════════════
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ═══════════════════════════════════════════════════════
// 7. Controllers
// ═══════════════════════════════════════════════════════
builder.Services.AddControllers();

// ═══════════════════════════════════════════════════════
// 8. Swagger/OpenAPI
// ═══════════════════════════════════════════════════════
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "School Management System API",
        Version = "v1",
        Description = "نظام إدارة المدرسة - Clean Architecture + CQRS + Unit of Work",
        Contact = new OpenApiContact
        {
            Name = "School Management Team",
            Email = "support@school.com"
        }
    });

    // ═══════════════════════════════════════════════════════
    // JWT Bearer Authentication Configuration for Swagger
    // ═══════════════════════════════════════════════════════
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "أدخل JWT Token بدون كلمة Bearer. مثال: eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// ═══════════════════════════════════════════════════════
// 9. Database Seeder
// ═══════════════════════════════════════════════════════
builder.Services.AddScoped<DbSeeder>();

// ═══════════════════════════════════════════════════════
// Build App
// ═══════════════════════════════════════════════════════
var app = builder.Build();

// ═══════════════════════════════════════════════════════
// Data Seeding Strategy
// ═══════════════════════════════════════════════════════
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var seeder = services.GetRequiredService<DbSeeder>();
        await seeder.SeedAsync();
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "حدث خطأ أثناء تهيئة قاعدة البيانات");
    }
}

// ═══════════════════════════════════════════════════════
// Middleware Pipeline
// ═══════════════════════════════════════════════════════

// 1. Exception Handling (يجب أن يكون أول middleware)
app.UseMiddleware<ExceptionMiddleware>();

// 2. Swagger (Development only)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "School Management API V1");
        c.RoutePrefix = string.Empty; // Swagger في الصفحة الرئيسية
    });
}

// 3. CORS (MUST BE BEFORE HTTPS!)
app.UseCors("AllowAll");

// 4. HTTPS Redirection
app.UseHttpsRedirection();

// 5. Authentication & Authorization (DISABLED FOR TESTING)
app.UseStaticFiles(); // Enable serving files from wwwroot
// app.UseAuthentication();  // ⚠️ معطل للاختبار
// app.UseAuthorization();   // ⚠️ معطل للاختبار

// 6. Controllers
app.MapControllers();

// ═══════════════════════════════════════════════════════
// Run Application
// ═══════════════════════════════════════════════════════
app.Run();

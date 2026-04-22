using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Smart_School_Managment_System.Core.Entities.Students;
using Smart_School_Managment_System.Infrastructure.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Infrastructure.Services
{
    public class AdmissionNumberGenerator
    {
        private readonly SchoolDbContext _context;
        private readonly ILogger<AdmissionNumberGenerator> _logger;

        public AdmissionNumberGenerator(SchoolDbContext context, ILogger<AdmissionNumberGenerator> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<string> GenerateAdmissionNumberAsync()
        {
            try
            {
                var currentYear = DateTime.Now.Year;
                var prefix = $"S{currentYear}-";
                var lastAdmissionNumber = await _context.Students
                    .Where(s => s.AdmissionNumber.StartsWith(prefix))
                    .OrderByDescending(s => s.AdmissionNumber)
                    .Select(s => s.AdmissionNumber)
                    .FirstOrDefaultAsync();

                int nextNumber = 1;
                if (!string.IsNullOrEmpty(lastAdmissionNumber))
                {
                    var lastNumberPart = lastAdmissionNumber.Replace(prefix, "");
                    if (int.TryParse(lastNumberPart, out int lastNumber))
                    {
                        nextNumber = lastNumber + 1;
                    }
                }
                var admissionNumber = $"{prefix}{nextNumber:D4}";
                _logger.LogInformation("تم توليد رقم قيد جديد: {AdmissionNumber}", admissionNumber);
                return admissionNumber;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء توليد رقم القيد");
                throw;
            }
        }
    }
}

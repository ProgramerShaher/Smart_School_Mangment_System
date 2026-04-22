using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Smart_School_Managment_System.Core.Entities.Fees;
using Smart_School_Managment_System.Core.Entities.Students;
using Smart_School_Managment_System.Core.Interfaces;
using Smart_School_Managment_System.Core.Interfaces.Services;

namespace Smart_School_Managment_System.Infrastructure.Services
{
    public class CsvReportingService : IReportingService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CsvReportingService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<byte[]> GenerateStudentReportAsync()
        {
            var students = await _unitOfWork.Repository<Student>().GetAllAsync();
            
            var csv = new StringBuilder();
            // Header
            csv.AppendLine("Student ID,Full Name,Admission No,Date Joined,Phone,Gender");

            // Data
            foreach (var student in students)
            {
                var line = $"{student.Id},{Escape(student.FirstName)} {Escape(student.LastName)},{Escape(student.AdmissionNumber)},{student.AdmissionDate:yyyy-MM-dd},{Escape(student.Phone)},{Escape(student.Gender)}";
                csv.AppendLine(line);
            }

            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<byte[]> GenerateFinancialReportAsync()
        {
            var payments = await _unitOfWork.Repository<Payment>().GetAllAsync();
            var sortedPayments = payments.OrderByDescending(p => p.PaymentDate).ToList();

            var csv = new StringBuilder();
            // Header
            csv.AppendLine("Payment ID,Date,Amount,Method,Transaction Ref");

            decimal total = 0;
            foreach (var payment in sortedPayments)
            {
                var line = $"{payment.Id},{payment.PaymentDate:yyyy-MM-dd HH:mm},{payment.AmountPaid},{Escape(payment.PaymentMethod)},{Escape(payment.TransactionReference)}";
                csv.AppendLine(line);
                total += payment.AmountPaid;
            }

            // Summary
            csv.AppendLine($",TOTAL,{total},,");

            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        private string Escape(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }
            return value;
        }
    }
}

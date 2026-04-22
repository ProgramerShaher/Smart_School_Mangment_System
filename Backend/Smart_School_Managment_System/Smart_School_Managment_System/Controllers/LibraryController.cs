using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.DTOs.Library;
using Smart_School_Managment_System.Core.Entities.Library;
using Smart_School_Managment_System.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// Library Controller - إدارة المكتبة
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class LibraryController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public LibraryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // ═══════════════════════════════════════════════════════
        // Books Management
        // ═══════════════════════════════════════════════════════

        /// <summary>
        /// Get all books
        /// </summary>
        [HttpGet("books")]
        [ProducesResponseType(typeof(List<BookDto>), 200)]
        public async Task<IActionResult> GetAllBooks()
        {
            var books = await _unitOfWork.Repository<Book>().GetAllAsync();
            var bookDtos = books.Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                ISBN = b.ISBN,
                Publisher = b.Publisher,
                PublicationYear = b.PublicationYear,
                Category = b.Category,
                Description = b.Description,
                TotalCopies = b.TotalCopies,
                AvailableCopies = b.AvailableCopies,
                ShelfLocation = b.ShelfLocation,
                Language = b.Language,
                Edition = b.Edition
            }).ToList();

            return Ok(new { success = true, data = bookDtos });
        }

        /// <summary>
        /// Get book by ID
        /// </summary>
        [HttpGet("books/{id}")]
        [ProducesResponseType(typeof(BookDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetBookById(long id)
        {
            var book = await _unitOfWork.Repository<Book>().GetByIdAsync((int)id);
            if (book == null)
                return NotFound(new { success = false, message = "الكتاب غير موجود" });

            var bookDto = new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                Publisher = book.Publisher,
                PublicationYear = book.PublicationYear,
                Category = book.Category,
                Description = book.Description,
                TotalCopies = book.TotalCopies,
                AvailableCopies = book.AvailableCopies,
                ShelfLocation = book.ShelfLocation,
                Language = book.Language,
                Edition = book.Edition
            };

            return Ok(new { success = true, data = bookDto });
        }

        /// <summary>
        /// Add new book
        /// </summary>
        [HttpPost("books")]
        [ProducesResponseType(typeof(BookDto), 201)]
        public async Task<IActionResult> AddBook([FromBody] CreateBookRequest request)
        {
            var book = new Book
            {
                Title = request.Title,
                Author = request.Author,
                ISBN = request.ISBN,
                Publisher = request.Publisher,
                PublicationYear = request.PublicationYear,
                Category = request.Category,
                Description = request.Description,
                TotalCopies = request.TotalCopies,
                AvailableCopies = request.TotalCopies,
                ShelfLocation = request.ShelfLocation,
                Language = request.Language ?? "Arabic",
                Edition = request.Edition
            };

            await _unitOfWork.Repository<Book>().AddAsync(book);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBookById), new { id = book.Id }, 
                new { success = true, message = "تم إضافة الكتاب بنجاح", data = book });
        }

        /// <summary>
        /// Search books
        /// </summary>
        [HttpGet("books/search")]
        [ProducesResponseType(typeof(List<BookDto>), 200)]
        public async Task<IActionResult> SearchBooks([FromQuery] string query)
        {
            var allBooks = await _unitOfWork.Repository<Book>().GetAllAsync();
            var books = allBooks.Where(b => 
                b.Title.Contains(query, System.StringComparison.OrdinalIgnoreCase) ||
                b.Author.Contains(query, System.StringComparison.OrdinalIgnoreCase) ||
                (b.ISBN != null && b.ISBN.Contains(query))
            ).Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                ISBN = b.ISBN,
                AvailableCopies = b.AvailableCopies,
                Category = b.Category
            }).ToList();

            return Ok(new { success = true, data = books });
        }

        // ═══════════════════════════════════════════════════════
        // Loans Management
        // ═══════════════════════════════════════════════════════

        /// <summary>
        /// Get all active loans
        /// </summary>
        [HttpGet("loans")]
        [ProducesResponseType(typeof(List<LoanDto>), 200)]
        public async Task<IActionResult> GetAllLoans()
        {
            var loans = await _unitOfWork.Repository<Loan>().GetAllAsync();
            return Ok(new { success = true, data = loans });
        }

        /// <summary>
        /// Get overdue loans
        /// </summary>
        [HttpGet("loans/overdue")]
        [ProducesResponseType(typeof(List<LoanDto>), 200)]
        public async Task<IActionResult> GetOverdueLoans()
        {
            var loans = await _unitOfWork.Repository<Loan>().GetAllAsync();
            var overdueLoans = loans.Where(l => 
                l.Status == Core.Enums.LoanStatus.Active && 
                l.DueDate < System.DateTime.UtcNow
            ).ToList();

            return Ok(new { success = true, data = overdueLoans, count = overdueLoans.Count });
        }

        /// <summary>
        /// Get student loans
        /// </summary>
        [HttpGet("loans/student/{studentId}")]
        [ProducesResponseType(typeof(List<LoanDto>), 200)]
        public async Task<IActionResult> GetStudentLoans(long studentId)
        {
            var loans = await _unitOfWork.Repository<Loan>().GetAllAsync();
            var studentLoans = loans.Where(l => l.StudentId == studentId).ToList();

            return Ok(new { success = true, data = studentLoans });
        }
    }

    #region Request DTOs

    public class CreateBookRequest
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public string Publisher { get; set; }
        public int PublicationYear { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public int TotalCopies { get; set; }
        public string ShelfLocation { get; set; }
        public string Language { get; set; }
        public int? Edition { get; set; }
    }

    #endregion
}

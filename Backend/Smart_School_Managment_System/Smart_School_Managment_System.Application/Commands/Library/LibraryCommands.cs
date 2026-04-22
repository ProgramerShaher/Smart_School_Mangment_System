using MediatR;
using Smart_School_Managment_System.Application.DTOs.Library;
using Smart_School_Managment_System.Application.Validators.Library;
using System;

namespace Smart_School_Managment_System.Application.Commands.Library
{
    // ================== BOOK COMMANDS ==================

    public class CreateBookCommand : IRequest<BookDto>
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public string Publisher { get; set; }
        public int PublicationYear { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
    }

    public class UpdateBookCommand : IRequest<BookDto>
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public string Publisher { get; set; }
        public int PublicationYear { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
    }

    public class DeleteBookCommand : IRequest<bool>
    {
        public long Id { get; set; }
    }

    // ================== COPY COMMANDS ==================

    public class AddBookCopyCommand : IRequest<AddBookCopyCommandValidator>
    {
        public long BookId { get; set; }
        public string CopyNumber { get; set; }
        public string Condition { get; set; } = "New";
    }

    public class UpdateBookCopyStatusCommand : IRequest<AddBookCopyCommandValidator>
    {
        public long Id { get; set; }
        public string Status { get; set; } // Available, Lost, Damaged, Loaned
        public string Condition { get; set; }
    }

    // ================== LOAN COMMANDS (The Critical Stuff ⭐) ==================

    public class CheckoutBookCommand : IRequest<LoanDto>
    {
        public long BookCopyId { get; set; }
        public long StudentId { get; set; }
        public DateTime DueDate { get; set; } = DateTime.UtcNow.AddDays(14); // Default 2 weeks
        public string Remarks { get; set; }
    }

    public class ReturnBookCommand : IRequest<LoanDto>
    {
        public long LoanId { get; set; }
        public DateTime ReturnDate { get; set; } = DateTime.UtcNow;
        public string BookCondition { get; set; } // Update condition if changed
        public string Remarks { get; set; }
    }
}

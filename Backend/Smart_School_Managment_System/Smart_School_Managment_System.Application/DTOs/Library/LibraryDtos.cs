using System;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.DTOs.Library
{
    public class BookDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public string Publisher { get; set; }
        public int PublicationYear { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public string ShelfLocation { get; set; }
        public string Language { get; set; }
        public int? Edition { get; set; }
    }

    public class LoanDto
    {
        public long Id { get; set; }
        public long BookCopyId { get; set; }
        public long StudentId { get; set; }
        public string StudentName { get; set; }
        public string BookTitle { get; set; }
        public string CopyNumber { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; }
        public decimal FineAmount { get; set; }
        public bool FinePaid { get; set; }
        public int DaysOverdue { get; set; }
    }

    public class LibraryStatisticsDto
    {
        public int TotalBooks { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public int BorrowedCopies { get; set; }
        public int ActiveLoans { get; set; }
        public int OverdueLoans { get; set; }
        public decimal TotalFinesCollected { get; set; }
        public decimal PendingFines { get; set; }
    }
}

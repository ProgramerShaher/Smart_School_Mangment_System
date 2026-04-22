using AutoMapper;
using Smart_School_Managment_System.Application.Commands.Library;
using Smart_School_Managment_System.Application.DTOs.Library;
using Smart_School_Managment_System.Core.Entities.Library;

namespace Smart_School_Managment_System.Application.Mappings
{
    public class LibraryMappingProfile : Profile
    {
        public LibraryMappingProfile()
        {
            // Book Mappings
            CreateMap<Book, BookDto>();
            //CreateMap<Book, BookDetailDto>();
            CreateMap<CreateBookCommand, Book>();
            CreateMap<UpdateBookCommand, Book>();

            // Copy Mappings
            //CreateMap<BookCopy, BookCopyDto>();
            CreateMap<AddBookCopyCommand, BookCopy>();

            // Loan Mappings
            CreateMap<Loan, LoanDto>()
                .ForMember(dest => dest.BookTitle, opt => opt.MapFrom(src => src.BookCopy != null && src.BookCopy.Book != null ? src.BookCopy.Book.Title : "Unknown"))
                .ForMember(dest => dest.BookCopyId, opt => opt.MapFrom(src => src.BookCopy != null ? src.BookCopy.BookId : 0))
                .ForMember(dest => dest.CopyNumber, opt => opt.MapFrom(src => src.BookCopy != null ? src.BookCopy.CopyNumber : ""))
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student != null ? src.Student.FullName : "Unknown"));

            //CreateMap<Loan, OverdueLoanDto>()
            //     .ForMember(dest => dest.BookTitle, opt => opt.MapFrom(src => src.BookCopy != null && src.BookCopy.Book != null ? src.BookCopy.Book.Title : "Unknown"))
            //     .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student != null ? src.Student.FullName : "Unknown"));
        }
    }
}

//using MediatR;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Smart_School_Managment_System.Application.Commands.Library;
//using System.Threading.Tasks;

//namespace Smart_School_Managment_System.Controllers
//{
//    [ApiController]
//    [Route("api/books")]
//    public class BooksController : BaseApiController
//    {
//        public BooksController(IMediator mediator) : base(mediator) { }

//        [HttpGet]
//        [Authorize(Policy = "Library.View")]
//        public async Task<IActionResult> GetAll(
//            [FromQuery] int pageNumber = 1, 
//            [FromQuery] int pageSize = 10,
//            [FromQuery] string searchTerm = null,
//             [FromQuery] string category = null)
//        {
//            var query = new GetAllBooksQuery 
//            { 
//                PageNumber = pageNumber, 
//                PageSize = pageSize,
//                SearchTerm = searchTerm,
//                Category = category
//            };
//            var result = await _mediator.Send(query);
//            return Ok(result);
//        }

//        [HttpGet("{id}")]
//        [Authorize(Policy = "Library.View")]
//        public async Task<IActionResult> GetById(long id)
//        {
//            var result = await _mediator.Send(new GetBookByIdQuery { Id = id });
//            return result != null ? Ok(result) : NotFound();
//        }

//        [HttpPost]
//        [Authorize(Policy = "Library.Manage")]
//        public async Task<IActionResult> Create([FromBody] CreateBookCommand command)
//        {
//            var result = await _mediator.Send(command);
//            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
//        }

//        [HttpPut("{id}")]
//        [Authorize(Policy = "Library.Manage")]
//        public async Task<IActionResult> Update(long id, [FromBody] UpdateBookCommand command)
//        {
//            if (id != command.Id) return BadRequest();
//            var result = await _mediator.Send(command);
//            return Ok(result);
//        }

//        [HttpDelete("{id}")]
//        [Authorize(Policy = "Library.Manage")]
//        public async Task<IActionResult> Delete(long id)
//        {
//            var result = await _mediator.Send(new DeleteBookCommand { Id = id });
//            return result ? Ok() : NotFound();
//        }

//        // Copies
//        [HttpPost("{bookId}/copies")]
//        [Authorize(Policy = "Library.Manage")]
//        public async Task<IActionResult> AddCopy(long bookId, [FromBody] AddBookCopyCommand command)
//        {
//            if (bookId != command.BookId) return BadRequest();
//            var result = await _mediator.Send(command);
//            return Ok(result);
//        }
//    }
//}

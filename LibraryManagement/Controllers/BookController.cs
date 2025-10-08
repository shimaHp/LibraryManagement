using LibraryManagement.DTOs.Book;
using LibraryManagement.Services.Implementations;
using LibraryManagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetAsync()
        {

            var books = await _bookService.GetAllAsync();
            if (!books.Any())
                return NotFound("No books found.");
            return Ok(books);
         
        }
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookDto>> GetByIdAsync(int id)
        {
            var book=await _bookService.GetByIdAsync(id);
            if(book == null) return NotFound($"Book with Id :{id} not found.");
            return Ok(book);

        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BookDto>> CreateAsync(CreateBookDto createBookDto)
        {
            
            var book =await _bookService.CreateAsync(createBookDto);
            if (book == null) return NotFound();
            return Ok(book);


        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BookDto>> UpdateAsynce(int id,CreateBookDto createBookDto)
        {
            var book = await _bookService.UpdateAsync(id, createBookDto);
            if (book == null) return NotFound();
            return Ok(book);
        }


    }
}

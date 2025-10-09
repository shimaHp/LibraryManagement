using LibraryManagement.DTOs.Book;
using LibraryManagement.DTOs.Borrower;
using LibraryManagement.Services.Implementations;
using LibraryManagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BorrowerController : ControllerBase
    {
        private readonly IBorrowerService _borrowerService;
        public BorrowerController(IBorrowerService borrowerService)
        {
            _borrowerService = borrowerService;

        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BorrowerDto>>> GetAll()
        {

            var borrowers = await _borrowerService.GetAllAsync();
            if (!borrowers.Any()) { return NotFound(); }
            return Ok(borrowers);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BorrowerDto>> GetById(int id)
        {
            var borrower = await _borrowerService.GetByIdAsync(id);
            if (borrower == null) return NotFound();
            return Ok(borrower);

        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BorrowerDto>> Create(CreateBorrowerDto createBorrowerDto)
        {
            var created = await _borrowerService.CreateBorrower(createBorrowerDto);

            if (created == null)
                return BadRequest();

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BorrowerDto>> Update(int id, CreateBorrowerDto createBorrowerDto)
        {
            var book = await _borrowerService.UpdateBorrower(id, createBorrowerDto);
            if (book == null) return NotFound();
            return Ok(book);
        }
        [HttpDelete("{id}")]

        public async Task<IActionResult> Delete (int id)
        {
            var success = await _borrowerService.DeleteBorrowerAsync(id);

            if (!success)
                return NotFound(); 

            return NoContent(); 
        }
    }

    }

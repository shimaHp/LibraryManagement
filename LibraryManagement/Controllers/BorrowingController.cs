using LibraryManagement.DTOs.Borrower;
using LibraryManagement.DTOs.Borrowing;
using LibraryManagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BorrowingController : ControllerBase
    {
        private readonly IBorrowingService _borrowingService;
        public BorrowingController(IBorrowingService borrowingService)
        {
            _borrowingService = borrowingService;
        }


        [HttpPost]
        public async Task<ActionResult<BorrowingDto>> BorrowBook(CreateBorrowingDto borrowingDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var borrowing = await _borrowingService.BorrowBookAsync(borrowingDto);
                return CreatedAtAction(nameof(GetBorrowerHistory),
                    new { borrowerId = borrowing.BorrowerId },
                    borrowing);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }



        [HttpPut("{id}/return")]
        public async Task<ActionResult<BorrowingDto>> ReturnBook(int id)
        {
            try
            {
                var borrowing = await _borrowingService.ReturnBookAsync(id);
                if (borrowing == null)
                    return NotFound(new { message = "Borrowing not found" });

                return Ok(borrowing);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("overdue")]
        public async Task<ActionResult<IEnumerable<BorrowingDto>>> GetOverdue()
        {
            var borrowings = await _borrowingService.GetOverdueBorrowingsAsync();
            return Ok(borrowings);
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<BorrowingDto>>> GetActive()
        {
            var borrowings = await _borrowingService.GetActiveBorrowingsAsync();
            return Ok(borrowings);
        }

        [HttpGet("borrower/{borrowerId}")]
        public async Task<ActionResult<IEnumerable<BorrowingDto>>> GetBorrowerHistory(int borrowerId)
        {
            var borrowings = await _borrowingService.GetBorrowerHistoryAsync(borrowerId);
            return Ok(borrowings);
        }
    }
}

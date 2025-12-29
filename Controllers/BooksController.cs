using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Librare.Models.Domain;
using Librare.Models.DTO;
using Librare.Repositories.Interface;

namespace Librare.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class BooksController : ControllerBase
    {
        public readonly IBookService _bookRepository;
        public BooksController(IBookService bookRepository) 
        {
            _bookRepository = bookRepository;
        }

        [Authorize(Roles = "User, Admin")]
        [HttpGet]
        public async Task<ActionResult<List<BookDTO>>> GetBooks()
        {
            var books = await _bookRepository.GetAllBooksAsync();

            var booksDTO = books.Select(b => new BookDTO
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                PublishedDate = b.PublishedDate
            }).ToList();

            return Ok(booksDTO);
        }

        [Authorize(Roles = "User, Admin")]
        [HttpGet("{id}")]
        public async Task<ActionResult<BookDTO>> GetBookById(Guid id)
        {
            var book = await _bookRepository.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            var bookDTO = new BookDTO
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishedDate = book.PublishedDate
            };

            return Ok(bookDTO);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<BookDTO>> AddBook([FromBody] BookDTO bookDTO)
        {
            var book = new Book
            {
                Title = bookDTO.Title,
                Author = bookDTO.Author,
                PublishedDate = bookDTO.PublishedDate
            };
            
            var createdBook = await _bookRepository.AddBookAsync(book);

            var createdBookDTO = new BookDTO
            {
                Id = createdBook.Id,
                Title = createdBook.Title,
                Author = createdBook.Author,
                PublishedDate = createdBook.PublishedDate
            };

            return CreatedAtAction(nameof(GetBookById), new { id = createdBook.Id }, createdBookDTO);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<BookDTO>> UpdateBook(Guid id, [FromBody] BookDTO bookDTO)
        {
            var book = new Book
            {
                Id = id,
                Title = bookDTO.Title,
                Author = bookDTO.Author,
                PublishedDate = bookDTO.PublishedDate
            };

            var updatedBook = await _bookRepository.UpdateBookAsync(book);

            if (updatedBook == null)
            {
                return NotFound();
            }

            var updatedBookDTO = new BookDTO
            {
                Id = updatedBook.Id,
                Title = updatedBook.Title,
                Author = updatedBook.Author,
                PublishedDate = updatedBook.PublishedDate
            };

            return Ok(updatedBookDTO);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(Guid id)
        {
            var deleted = await _bookRepository.DeleteBookAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}

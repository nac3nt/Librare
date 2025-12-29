using Microsoft.EntityFrameworkCore;
using Librare.Data;
using Librare.Models.Domain;
using Librare.Repositories.Interface;

namespace Librare.Repositories.Class
{
    public class BookService: IBookService
    {
        private readonly AppDbContext _db;
        public BookService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Book> AddBookAsync(Book book)
        {
            await _db.Books.AddAsync(book);
            await _db.SaveChangesAsync();

            return book;
        }

        public async Task<bool> DeleteBookAsync(Guid id)
        {
            var book = await _db.Books.FindAsync(id);
            if (book == null)
            {
                return false;
            }

            _db.Books.Remove(book);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<List<Book>> GetAllBooksAsync()
        {
            var books = await _db.Books.ToListAsync();
            return books;
        }

        public async Task<Book?> GetBookByIdAsync(Guid id)
        {
            var book =  await _db.Books.FindAsync(id);
            if (book == null)
            {
                return null;
            }
            return book;
        }

        public async Task<Book?> UpdateBookAsync(Book book)
        {
            var existingBook = await _db.Books.FindAsync(book.Id);
            if (existingBook == null)
            {
                return null;
            }

            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.PublishedDate = book.PublishedDate;

            await _db.SaveChangesAsync();
            return existingBook;
        }
    }
}

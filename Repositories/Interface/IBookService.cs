using Librare.Models.Domain;

namespace Librare.Repositories.Interface
{
    public interface IBookService
    {
        public Task<List<Book>> GetAllBooksAsync();
        public Task<Book?> GetBookByIdAsync(Guid id);
        public Task<Book> AddBookAsync(Book book);
        public Task<Book?> UpdateBookAsync(Book book);
        public Task<bool> DeleteBookAsync(Guid id);
    }
}

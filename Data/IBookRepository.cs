using WordWell.Models;

namespace WordWell.Data
{
    /// <summary>
    /// Interface for BookRepository to enable proper dependency injection and testing
    /// </summary>
    public interface IBookRepository
    {
        Task<List<Book>> GetAllBooksAsync();
        List<Book> GetAllBooks();
        Task<PagedResult<Book>> GetBooksWithFilterAsync(BookFilterRequest filter);
        PagedResult<Book> GetBooksWithFilter(BookFilterRequest filter);
        Task<Book?> GetBookByIdAsync(string id);
        Book? GetBookById(string id);
        Task<Book> AddBookAsync(Book book);
        Book AddBook(Book book);
        Task<bool> UpdateBookAsync(string id, Book updatedBook);
        bool UpdateBook(string id, Book updatedBook);
        Task<bool> DeleteBookAsync(string id);
        bool DeleteBook(string id);
        Task<bool> BookExistsAsync(string id);
        bool BookExists(string id);
        Task<List<Book>> GetBooksByAuthorAsync(string author);
        List<Book> GetBooksByAuthor(string author);
        Task<List<Book>> GetBooksByPublisherAsync(string publisher);
        List<Book> GetBooksByPublisher(string publisher);
        Task<List<Book>> GetBooksByTitleAsync(string title);
        List<Book> GetBooksByTitle(string title);
    }
}

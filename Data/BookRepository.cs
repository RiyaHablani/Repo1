using Microsoft.EntityFrameworkCore;
using WordWell.Models;

namespace WordWell.Data
{
    public class BookRepository : IBookRepository
    {
        private readonly WordWellDbContext _context;
        private readonly ILogger<BookRepository> _logger;

        public BookRepository(WordWellDbContext context, ILogger<BookRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Book>> GetAllBooksAsync()
        {
            _logger.LogInformation("Retrieving all books");
            return await _context.Books.ToListAsync();
        }

        public List<Book> GetAllBooks()
        {
            _logger.LogInformation("Retrieving all books");
            return _context.Books.ToList();
        }

        public async Task<PagedResult<Book>> GetBooksWithFilterAsync(BookFilterRequest filter)
        {
            _logger.LogInformation("Filtering books with parameters: Page={Page}, Size={Size}, Id={Id}, Author={Author}", 
                filter.PageNumber, filter.PageSize, filter.Id, filter.Author);

            var query = _context.Books.AsQueryable();

            // Apply filters using LINQ
            if (!string.IsNullOrEmpty(filter.Id))
            {
                query = query.Where(b => b.Id.Contains(filter.Id));
            }

            if (!string.IsNullOrEmpty(filter.Title))
            {
                query = query.Where(b => b.Title.ToLower().Contains(filter.Title.ToLower()));
            }

            if (!string.IsNullOrEmpty(filter.Author))
            {
                query = query.Where(b => b.Author.ToLower().Contains(filter.Author.ToLower()));
            }

            if (!string.IsNullOrEmpty(filter.Description))
            {
                query = query.Where(b => b.Description.ToLower().Contains(filter.Description.ToLower()));
            }

            if (!string.IsNullOrEmpty(filter.Genre))
            {
                query = query.Where(b => b.Genre.ToLower().Contains(filter.Genre.ToLower()));
            }

            if (!string.IsNullOrEmpty(filter.Publisher))
            {
                query = query.Where(b => b.Publisher.ToLower().Contains(filter.Publisher.ToLower()));
            }

            if (filter.PublicationYear.HasValue)
            {
                query = query.Where(b => b.PublicationYear == filter.PublicationYear.Value);
            }

            if (filter.MinPublicationYear.HasValue)
            {
                query = query.Where(b => b.PublicationYear >= filter.MinPublicationYear.Value);
            }

            if (filter.MaxPublicationYear.HasValue)
            {
                query = query.Where(b => b.PublicationYear <= filter.MaxPublicationYear.Value);
            }

            // Apply sorting using LINQ
            if (!string.IsNullOrEmpty(filter.SortBy))
            {
                switch (filter.SortBy.ToLower())
                {
                    case "id":
                        query = filter.SortOrder?.ToLower() == "desc" 
                            ? query.OrderByDescending(b => b.Id) 
                            : query.OrderBy(b => b.Id);
                        break;
                    case "title":
                        query = filter.SortOrder?.ToLower() == "desc" 
                            ? query.OrderByDescending(b => b.Title) 
                            : query.OrderBy(b => b.Title);
                        break;
                    case "author":
                        query = filter.SortOrder?.ToLower() == "desc" 
                            ? query.OrderByDescending(b => b.Author) 
                            : query.OrderBy(b => b.Author);
                        break;
                    case "genre":
                        query = filter.SortOrder?.ToLower() == "desc" 
                            ? query.OrderByDescending(b => b.Genre) 
                            : query.OrderBy(b => b.Genre);
                        break;
                    case "publisher":
                        query = filter.SortOrder?.ToLower() == "desc" 
                            ? query.OrderByDescending(b => b.Publisher) 
                            : query.OrderBy(b => b.Publisher);
                        break;
                    case "publicationyear":
                        query = filter.SortOrder?.ToLower() == "desc" 
                            ? query.OrderByDescending(b => b.PublicationYear) 
                            : query.OrderBy(b => b.PublicationYear);
                        break;
                    default:
                        query = query.OrderBy(b => b.Id);
                        break;
                }
            }
            else
            {
                query = query.OrderBy(b => b.Id);
            }

            var totalCount = await query.CountAsync();
            _logger.LogInformation("Found {Count} books matching filter criteria", totalCount);

            // Apply pagination using LINQ
            var pagedData = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return new PagedResult<Book>
            {
                Data = pagedData,
                TotalCount = totalCount,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize
            };
        }

        public PagedResult<Book> GetBooksWithFilter(BookFilterRequest filter)
        {
            _logger.LogInformation("Filtering books with parameters: Page={Page}, Size={Size}, Id={Id}, Author={Author}", 
                filter.PageNumber, filter.PageSize, filter.Id, filter.Author);

            var query = _context.Books.AsQueryable();

            // Apply filters using LINQ
            if (!string.IsNullOrEmpty(filter.Id))
            {
                query = query.Where(b => b.Id.Contains(filter.Id));
            }

            if (!string.IsNullOrEmpty(filter.Title))
            {
                query = query.Where(b => b.Title.ToLower().Contains(filter.Title.ToLower()));
            }

            if (!string.IsNullOrEmpty(filter.Author))
            {
                query = query.Where(b => b.Author.ToLower().Contains(filter.Author.ToLower()));
            }

            if (!string.IsNullOrEmpty(filter.Description))
            {
                query = query.Where(b => b.Description.ToLower().Contains(filter.Description.ToLower()));
            }

            if (!string.IsNullOrEmpty(filter.Genre))
            {
                query = query.Where(b => b.Genre.ToLower().Contains(filter.Genre.ToLower()));
            }

            if (!string.IsNullOrEmpty(filter.Publisher))
            {
                query = query.Where(b => b.Publisher.ToLower().Contains(filter.Publisher.ToLower()));
            }

            if (filter.PublicationYear.HasValue)
            {
                query = query.Where(b => b.PublicationYear == filter.PublicationYear.Value);
            }

            if (filter.MinPublicationYear.HasValue)
            {
                query = query.Where(b => b.PublicationYear >= filter.MinPublicationYear.Value);
            }

            if (filter.MaxPublicationYear.HasValue)
            {
                query = query.Where(b => b.PublicationYear <= filter.MaxPublicationYear.Value);
            }

            // Apply sorting using LINQ
            if (!string.IsNullOrEmpty(filter.SortBy))
            {
                switch (filter.SortBy.ToLower())
                {
                    case "id":
                        query = filter.SortOrder?.ToLower() == "desc" 
                            ? query.OrderByDescending(b => b.Id) 
                            : query.OrderBy(b => b.Id);
                        break;
                    case "title":
                        query = filter.SortOrder?.ToLower() == "desc" 
                            ? query.OrderByDescending(b => b.Title) 
                            : query.OrderBy(b => b.Title);
                        break;
                    case "author":
                        query = filter.SortOrder?.ToLower() == "desc" 
                            ? query.OrderByDescending(b => b.Author) 
                            : query.OrderBy(b => b.Author);
                        break;
                    case "genre":
                        query = filter.SortOrder?.ToLower() == "desc" 
                            ? query.OrderByDescending(b => b.Genre) 
                            : query.OrderBy(b => b.Genre);
                        break;
                    case "publisher":
                        query = filter.SortOrder?.ToLower() == "desc" 
                            ? query.OrderByDescending(b => b.Publisher) 
                            : query.OrderBy(b => b.Publisher);
                        break;
                    case "publicationyear":
                        query = filter.SortOrder?.ToLower() == "desc" 
                            ? query.OrderByDescending(b => b.PublicationYear) 
                            : query.OrderBy(b => b.PublicationYear);
                        break;
                    default:
                        query = query.OrderBy(b => b.Id);
                        break;
                }
            }
            else
            {
                query = query.OrderBy(b => b.Id);
            }

            var totalCount = query.Count();
            _logger.LogInformation("Found {Count} books matching filter criteria", totalCount);

            // Apply pagination using LINQ
            var pagedData = query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToList();

            return new PagedResult<Book>
            {
                Data = pagedData,
                TotalCount = totalCount,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize
            };
        }

        public async Task<Book?> GetBookByIdAsync(string id)
        {
            _logger.LogInformation("Retrieving book with ID: {Id}", id);
            var book = await _context.Books.FindAsync(id);
            
            if (book != null)
            {
                _logger.LogInformation("Book found with ID: {Id}", id);
            }
            else
            {
                _logger.LogWarning("Book not found with ID: {Id}", id);
            }
            
            return book;
        }

        public Book? GetBookById(string id)
        {
            _logger.LogInformation("Retrieving book with ID: {Id}", id);
            var book = _context.Books.Find(id);
            
            if (book != null)
            {
                _logger.LogInformation("Book found with ID: {Id}", id);
            }
            else
            {
                _logger.LogWarning("Book not found with ID: {Id}", id);
            }
            
            return book;
        }

        public async Task<Book> AddBookAsync(Book book)
        {
            _logger.LogInformation("Adding new book with ID: {Id}, Title: {Title}", book.Id, book.Title);
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Book added successfully");
            return book;
        }

        public Book AddBook(Book book)
        {
            _logger.LogInformation("Adding new book with ID: {Id}, Title: {Title}", book.Id, book.Title);
            _context.Books.Add(book);
            _context.SaveChanges();
            _logger.LogInformation("Book added successfully");
            return book;
        }

        public async Task<bool> UpdateBookAsync(string id, Book updatedBook)
        {
            _logger.LogInformation("Updating book with ID: {Id}", id);
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                _logger.LogWarning("Book not found for update with ID: {Id}", id);
                return false;
            }

            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.Description = updatedBook.Description;
            book.Genre = updatedBook.Genre;
            book.Publisher = updatedBook.Publisher;
            book.PublicationYear = updatedBook.PublicationYear;
            book.AuthorId = updatedBook.AuthorId;

            var result = await _context.SaveChangesAsync();
            _logger.LogInformation("Book updated successfully with ID: {Id}", id);
            return result > 0;
        }

        public bool UpdateBook(string id, Book updatedBook)
        {
            _logger.LogInformation("Updating book with ID: {Id}", id);
            var book = _context.Books.Find(id);
            if (book == null)
            {
                _logger.LogWarning("Book not found for update with ID: {Id}", id);
                return false;
            }

            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.Description = updatedBook.Description;
            book.Genre = updatedBook.Genre;
            book.Publisher = updatedBook.Publisher;
            book.PublicationYear = updatedBook.PublicationYear;
            book.AuthorId = updatedBook.AuthorId;

            var result = _context.SaveChanges();
            _logger.LogInformation("Book updated successfully with ID: {Id}", id);
            return result > 0;
        }

        public async Task<bool> DeleteBookAsync(string id)
        {
            _logger.LogInformation("Deleting book with ID: {Id}", id);
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                _logger.LogWarning("Book not found for deletion with ID: {Id}", id);
                return false;
            }

            _context.Books.Remove(book);
            var result = await _context.SaveChangesAsync();
            _logger.LogInformation("Book deleted successfully with ID: {Id}", id);
            return result > 0;
        }

        public bool DeleteBook(string id)
        {
            _logger.LogInformation("Deleting book with ID: {Id}", id);
            var book = _context.Books.Find(id);
            if (book == null)
            {
                _logger.LogWarning("Book not found for deletion with ID: {Id}", id);
                return false;
            }

            _context.Books.Remove(book);
            var result = _context.SaveChanges();
            _logger.LogInformation("Book deleted successfully with ID: {Id}", id);
            return result > 0;
        }

        public async Task<bool> BookExistsAsync(string id)
        {
            return await _context.Books.AnyAsync(b => b.Id == id);
        }

        public bool BookExists(string id)
        {
            return _context.Books.Any(b => b.Id == id);
        }

        public async Task<List<Book>> GetBooksByAuthorAsync(string author)
        {
            _logger.LogInformation("Retrieving books by author: {Author}", author);
            return await _context.Books
                .Where(b => b.Author.ToLower().Contains(author.ToLower()))
                .ToListAsync();
        }

        public List<Book> GetBooksByAuthor(string author)
        {
            _logger.LogInformation("Retrieving books by author: {Author}", author);
            return _context.Books
                .Where(b => b.Author.ToLower().Contains(author.ToLower()))
                .ToList();
        }

        public async Task<List<Book>> GetBooksByPublisherAsync(string publisher)
        {
            _logger.LogInformation("Retrieving books by publisher: {Publisher}", publisher);
            return await _context.Books
                .Where(b => b.Publisher.ToLower().Contains(publisher.ToLower()))
                .ToListAsync();
        }

        public List<Book> GetBooksByPublisher(string publisher)
        {
            _logger.LogInformation("Retrieving books by publisher: {Publisher}", publisher);
            return _context.Books
                .Where(b => b.Publisher.ToLower().Contains(publisher.ToLower()))
                .ToList();
        }

        public async Task<List<Book>> GetBooksByTitleAsync(string title)
        {
            _logger.LogInformation("Retrieving books by title: {Title}", title);
            return await _context.Books
                .Where(b => b.Title.ToLower().Contains(title.ToLower()))
                .ToListAsync();
        }

        public List<Book> GetBooksByTitle(string title)
        {
            _logger.LogInformation("Retrieving books by title: {Title}", title);
            return _context.Books
                .Where(b => b.Title.ToLower().Contains(title.ToLower()))
                .ToList();
        }
    }
}

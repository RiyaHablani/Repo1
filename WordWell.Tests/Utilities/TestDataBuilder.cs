using WordWell.Models;

namespace WordWell.Tests.Utilities
{
    /// <summary>
    /// Helper class to create test data for unit tests
    /// This makes it easy to create test objects with different properties
    /// </summary>
    public static class TestDataBuilder
    {
        /// <summary>
        /// Creates a test user with default values
        /// </summary>
        public static User CreateUser(int id = 1, string username = "testuser", string email = "test@example.com", string role = "Standard User")
        {
            return new User
            {
                Id = id,
                Username = username,
                Email = email,
                Role = role
            };
        }

        /// <summary>
        /// Creates a test book with default values
        /// </summary>
        public static Book CreateBook(string id = "1", string title = "Test Book", string author = "Test Author", 
            string description = "Test Description", string genre = "Fiction", string publisher = "Test Publisher", 
            int publicationYear = 2023)
        {
            return new Book
            {
                Id = id,
                Title = title,
                Author = author,
                Description = description,
                Genre = genre,
                Publisher = publisher,
                PublicationYear = publicationYear
            };
        }

        /// <summary>
        /// Creates a test user filter request
        /// </summary>
        public static UserFilterRequest CreateUserFilterRequest(int? id = null, string? username = null, 
            string? email = null, string? role = null, int pageNumber = 1, int pageSize = 10, 
            string? sortBy = null, string? sortOrder = "asc")
        {
            return new UserFilterRequest
            {
                Id = id,
                Username = username,
                Email = email,
                Role = role,
                PageNumber = pageNumber,
                PageSize = pageSize,
                SortBy = sortBy,
                SortOrder = sortOrder
            };
        }

        /// <summary>
        /// Creates a test book filter request
        /// </summary>
        public static BookFilterRequest CreateBookFilterRequest(string? id = null, string? title = null, 
            string? author = null, string? genre = null, string? publisher = null, int? publicationYear = null,
            int pageNumber = 1, int pageSize = 10, string? sortBy = null, string? sortOrder = "asc")
        {
            return new BookFilterRequest
            {
                Id = id,
                Title = title,
                Author = author,
                Genre = genre,
                Publisher = publisher,
                PublicationYear = publicationYear,
                PageNumber = pageNumber,
                PageSize = pageSize,
                SortBy = sortBy,
                SortOrder = sortOrder
            };
        }

        /// <summary>
        /// Creates a test paginated result
        /// </summary>
        public static PagedResult<T> CreatePagedResult<T>(List<T> data, int totalCount, int pageNumber, int pageSize)
        {
            return new PagedResult<T>
            {
                Data = data,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        /// <summary>
        /// Creates a list of test users
        /// </summary>
        public static List<User> CreateTestUsers()
        {
            return new List<User>
            {
                CreateUser(1, "admin", "admin@wordwell.com", "Admin"),
                CreateUser(2, "author1", "author1@wordwell.com", "Author"),
                CreateUser(3, "author2", "author2@wordwell.com", "Author"),
                CreateUser(4, "user1", "user1@wordwell.com", "Standard User"),
                CreateUser(5, "user2", "user2@wordwell.com", "Standard User")
            };
        }

        /// <summary>
        /// Creates a list of test books
        /// </summary>
        public static List<Book> CreateTestBooks()
        {
            return new List<Book>
            {
                CreateBook("1", "The Great Adventure", "John Smith", "An epic tale of adventure", "Fiction", "Adventure Books", 2020),
                CreateBook("2", "Science and Technology", "Dr. Jane Wilson", "A comprehensive guide", "Non-Fiction", "Science Press", 2021),
                CreateBook("3", "Mystery of the Lost City", "Robert Brown", "A thrilling mystery", "Mystery", "Mystery House", 2019),
                CreateBook("4", "Programming Fundamentals", "Sarah Johnson", "Learn programming", "Educational", "Tech Publications", 2022),
                CreateBook("5", "Love and Life", "Emily Davis", "A romantic story", "Romance", "Heart Books", 2023)
            };
        }
    }
}


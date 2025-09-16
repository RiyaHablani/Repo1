using Microsoft.EntityFrameworkCore;
using WordWell.Models;

namespace WordWell.Data
{
    public class UserRepository : IUserRepository
    {
        private readonly WordWellDbContext _context;
        private readonly ILogger<UserRepository> _logger;

        public UserRepository(WordWellDbContext context, ILogger<UserRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            _logger.LogInformation("Retrieving all users");
            return await _context.Users.ToListAsync();
        }

        public List<User> GetAllUsers()
        {
            _logger.LogInformation("Retrieving all users");
            return _context.Users.ToList();
        }

        public async Task<PagedResult<User>> GetUsersWithFilterAsync(UserFilterRequest filter)
        {
            _logger.LogInformation("Filtering users with parameters: Page={Page}, Size={Size}, Username={Username}, Role={Role}", 
                filter.PageNumber, filter.PageSize, filter.Username, filter.Role);

            var query = _context.Users.AsQueryable();

            // Apply filters using LINQ
            if (filter.Id.HasValue)
            {
                query = query.Where(u => u.Id == filter.Id.Value);
            }

            if (!string.IsNullOrEmpty(filter.Username))
            {
                query = query.Where(u => u.Username.ToLower().Contains(filter.Username.ToLower()));
            }

            if (!string.IsNullOrEmpty(filter.Email))
            {
                query = query.Where(u => u.Email.ToLower().Contains(filter.Email.ToLower()));
            }

            if (!string.IsNullOrEmpty(filter.Role))
            {
                query = query.Where(u => u.Role.ToLower().Contains(filter.Role.ToLower()));
            }

            // Apply sorting using LINQ
            if (!string.IsNullOrEmpty(filter.SortBy))
            {
                switch (filter.SortBy.ToLower())
                {
                    case "id":
                        query = filter.SortOrder?.ToLower() == "desc" 
                            ? query.OrderByDescending(u => u.Id) 
                            : query.OrderBy(u => u.Id);
                        break;
                    case "username":
                        query = filter.SortOrder?.ToLower() == "desc" 
                            ? query.OrderByDescending(u => u.Username) 
                            : query.OrderBy(u => u.Username);
                        break;
                    case "email":
                        query = filter.SortOrder?.ToLower() == "desc" 
                            ? query.OrderByDescending(u => u.Email) 
                            : query.OrderBy(u => u.Email);
                        break;
                    case "role":
                        query = filter.SortOrder?.ToLower() == "desc" 
                            ? query.OrderByDescending(u => u.Role) 
                            : query.OrderBy(u => u.Role);
                        break;
                    default:
                        query = query.OrderBy(u => u.Id);
                        break;
                }
            }
            else
            {
                query = query.OrderBy(u => u.Id);
            }

            var totalCount = await query.CountAsync();
            _logger.LogInformation("Found {Count} users matching filter criteria", totalCount);

            // Apply pagination using LINQ
            var pagedData = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return new PagedResult<User>
            {
                Data = pagedData,
                TotalCount = totalCount,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize
            };
        }

        public PagedResult<User> GetUsersWithFilter(UserFilterRequest filter)
        {
            _logger.LogInformation("Filtering users with parameters: Page={Page}, Size={Size}, Username={Username}, Role={Role}", 
                filter.PageNumber, filter.PageSize, filter.Username, filter.Role);

            var query = _context.Users.AsQueryable();

            // Apply filters using LINQ
            if (filter.Id.HasValue)
            {
                query = query.Where(u => u.Id == filter.Id.Value);
            }

            if (!string.IsNullOrEmpty(filter.Username))
            {
                query = query.Where(u => u.Username.ToLower().Contains(filter.Username.ToLower()));
            }

            if (!string.IsNullOrEmpty(filter.Email))
            {
                query = query.Where(u => u.Email.ToLower().Contains(filter.Email.ToLower()));
            }

            if (!string.IsNullOrEmpty(filter.Role))
            {
                query = query.Where(u => u.Role.ToLower().Contains(filter.Role.ToLower()));
            }

            // Apply sorting using LINQ
            if (!string.IsNullOrEmpty(filter.SortBy))
            {
                switch (filter.SortBy.ToLower())
                {
                    case "id":
                        query = filter.SortOrder?.ToLower() == "desc" 
                            ? query.OrderByDescending(u => u.Id) 
                            : query.OrderBy(u => u.Id);
                        break;
                    case "username":
                        query = filter.SortOrder?.ToLower() == "desc" 
                            ? query.OrderByDescending(u => u.Username) 
                            : query.OrderBy(u => u.Username);
                        break;
                    case "email":
                        query = filter.SortOrder?.ToLower() == "desc" 
                            ? query.OrderByDescending(u => u.Email) 
                            : query.OrderBy(u => u.Email);
                        break;
                    case "role":
                        query = filter.SortOrder?.ToLower() == "desc" 
                            ? query.OrderByDescending(u => u.Role) 
                            : query.OrderBy(u => u.Role);
                        break;
                    default:
                        query = query.OrderBy(u => u.Id);
                        break;
                }
            }
            else
            {
                query = query.OrderBy(u => u.Id);
            }

            var totalCount = query.Count();
            _logger.LogInformation("Found {Count} users matching filter criteria", totalCount);

            // Apply pagination using LINQ
            var pagedData = query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToList();

            return new PagedResult<User>
            {
                Data = pagedData,
                TotalCount = totalCount,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize
            };
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            _logger.LogInformation("Retrieving user with ID: {Id}", id);
            var user = await _context.Users.FindAsync(id);
            
            if (user != null)
            {
                _logger.LogInformation("User found with ID: {Id}", id);
            }
            else
            {
                _logger.LogWarning("User not found with ID: {Id}", id);
            }
            
            return user;
        }

        public User? GetUserById(int id)
        {
            _logger.LogInformation("Retrieving user with ID: {Id}", id);
            var user = _context.Users.Find(id);
            
            if (user != null)
            {
                _logger.LogInformation("User found with ID: {Id}", id);
            }
            else
            {
                _logger.LogWarning("User not found with ID: {Id}", id);
            }
            
            return user;
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            _logger.LogInformation("Retrieving user with username: {Username}", username);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            
            if (user != null)
            {
                _logger.LogInformation("User found with username: {Username}", username);
            }
            else
            {
                _logger.LogWarning("User not found with username: {Username}", username);
            }
            
            return user;
        }

        public User? GetUserByUsername(string username)
        {
            _logger.LogInformation("Retrieving user with username: {Username}", username);
            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            
            if (user != null)
            {
                _logger.LogInformation("User found with username: {Username}", username);
            }
            else
            {
                _logger.LogWarning("User not found with username: {Username}", username);
            }
            
            return user;
        }

        public async Task<User> CreateUserAsync(User user)
        {
            _logger.LogInformation("Creating new user with username: {Username}", user.Username);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            _logger.LogInformation("User created successfully with ID: {Id}", user.Id);
            return user;
        }

        public User CreateUser(User user)
        {
            _logger.LogInformation("Creating new user with username: {Username}", user.Username);
            _context.Users.Add(user);
            _context.SaveChanges();
            _logger.LogInformation("User created successfully with ID: {Id}", user.Id);
            return user;
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            _logger.LogInformation("Updating user with ID: {Id}", user.Id);
            _context.Users.Update(user);
            var result = await _context.SaveChangesAsync();
            _logger.LogInformation("User updated successfully with ID: {Id}", user.Id);
            return result > 0;
        }

        public bool UpdateUser(User user)
        {
            _logger.LogInformation("Updating user with ID: {Id}", user.Id);
            _context.Users.Update(user);
            var result = _context.SaveChanges();
            _logger.LogInformation("User updated successfully with ID: {Id}", user.Id);
            return result > 0;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            _logger.LogInformation("Deleting user with ID: {Id}", id);
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                _logger.LogWarning("User not found for deletion with ID: {Id}", id);
                return false;
            }

            _context.Users.Remove(user);
            var result = await _context.SaveChangesAsync();
            _logger.LogInformation("User deleted successfully with ID: {Id}", id);
            return result > 0;
        }

        public bool DeleteUser(int id)
        {
            _logger.LogInformation("Deleting user with ID: {Id}", id);
            var user = _context.Users.Find(id);
            if (user == null)
            {
                _logger.LogWarning("User not found for deletion with ID: {Id}", id);
                return false;
            }

            _context.Users.Remove(user);
            var result = _context.SaveChanges();
            _logger.LogInformation("User deleted successfully with ID: {Id}", id);
            return result > 0;
        }

        public List<string> GetAllRoles()
        {
            _logger.LogInformation("Retrieving all roles");
            var roles = new List<string> { "Admin", "Author", "Standard User" };
            return roles;
        }

        public async Task<bool> UserExistsAsync(int id)
        {
            return await _context.Users.AnyAsync(u => u.Id == id);
        }

        public bool UserExists(int id)
        {
            return _context.Users.Any(u => u.Id == id);
        }

        public async Task<bool> UsernameExistsAsync(string username)
        {
            return await _context.Users.AnyAsync(u => u.Username == username);
        }

        public bool UsernameExists(string username)
        {
            return _context.Users.Any(u => u.Username == username);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        public bool EmailExists(string email)
        {
            return _context.Users.Any(u => u.Email == email);
        }
    }
}

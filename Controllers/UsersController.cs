using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordWell.Data;
using WordWell.Models;

namespace WordWell.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Require authentication for all endpoints
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserRepository userRepository, ILogger<UsersController> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        /// <summary>
        /// Get users with search and filtering
        /// </summary>
        /// <param name="id">Filter by user ID (exact match)</param>
        /// <param name="username">Filter by username (partial match)</param>
        /// <param name="email">Filter by email (partial match)</param>
        /// <param name="role">Filter by role (partial match)</param>
        /// <param name="pageNumber">Page number (default: 1)</param>
        /// <param name="pageSize">Page size (default: 10)</param>
        /// <param name="sortBy">Sort by field (id, username, email, role)</param>
        /// <param name="sortOrder">Sort order (asc or desc, default: asc)</param>
        /// <returns>Paginated and filtered list of users</returns>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public ActionResult<PagedResult<User>> GetUsers(
            [FromQuery] int? id = null,
            [FromQuery] string? username = null,
            [FromQuery] string? email = null,
            [FromQuery] string? role = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? sortOrder = "asc")
        {
            try
            {
                _logger.LogInformation("Getting users with filters - Page: {PageNumber}, Size: {PageSize}, Username: {Username}", 
                    pageNumber, pageSize, username);

                var filter = new UserFilterRequest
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

                var result = _userRepository.GetUsersWithFilter(filter);
                _logger.LogInformation("Successfully retrieved {Count} users", result.Data.Count);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting users");
                return StatusCode(500, "An error occurred while processing your request");
            }
        }

        /// <summary>
        /// Search users by username (partial match)
        /// </summary>
        /// <param name="username">Username to search for</param>
        /// <returns>List of users containing the username</returns>
        [HttpGet("search/username")]
        public ActionResult<List<User>> SearchUsersByUsername([FromQuery] string username)
        {
            try
            {
                _logger.LogInformation("Searching users by username: {Username}", username);
                var users = _userRepository.GetAllUsers();
                var searchResults = users.Where(u => u.Username.ToLower().Contains(username.ToLower())).ToList();
                _logger.LogInformation("Found {Count} users by username: {Username}", searchResults.Count, username);
                return Ok(searchResults);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching users by username");
                return StatusCode(500, "An error occurred while processing your request");
            }
        }

        /// <summary>
        /// Search users by role (partial match)
        /// </summary>
        /// <param name="role">Role to search for</param>
        /// <returns>List of users containing the role</returns>
        [HttpGet("search/role")]
        public ActionResult<List<User>> SearchUsersByRole([FromQuery] string role)
        {
            try
            {
                _logger.LogInformation("Searching users by role: {Role}", role);
                var users = _userRepository.GetAllUsers();
                var searchResults = users.Where(u => u.Role.ToLower().Contains(role.ToLower())).ToList();
                _logger.LogInformation("Found {Count} users by role: {Role}", searchResults.Count, role);
                return Ok(searchResults);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching users by role");
                return StatusCode(500, "An error occurred while processing your request");
            }
        }

        // GET: api/users/{id}
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public ActionResult<User> GetUserById(int id)
        {
            try
            {
                _logger.LogInformation("Getting user by ID: {Id}", id);
                var user = _userRepository.GetUserById(id);
                if (user == null)
                {
                    _logger.LogWarning("User not found with ID: {Id}", id);
                    return NotFound($"User with ID {id} not found.");
                }
                _logger.LogInformation("Successfully retrieved user with ID: {Id}", id);
                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting user with ID: {Id}", id);
                return StatusCode(500, "An error occurred while processing your request");
            }
        }

        // GET: api/users/roles
        [HttpGet("roles")]
        [Authorize(Roles = "Admin")]
        public ActionResult<List<string>> GetAllRoles()
        {
            try
            {
                _logger.LogInformation("Getting all roles");
                var roles = _userRepository.GetAllRoles();
                _logger.LogInformation("Successfully retrieved {Count} roles", roles.Count);
                return Ok(roles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting roles");
                return StatusCode(500, "An error occurred while processing your request");
            }
        }
    }
}
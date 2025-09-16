using Microsoft.AspNetCore.Mvc;
using WordWell.Data;
using WordWell.Models;
using WordWell.Services;

namespace WordWell.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly AuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IUserRepository userRepository, AuthService authService, ILogger<AuthController> logger)
        {
            _userRepository = userRepository;
            _authService = authService;
            _logger = logger;
        }

        /// <summary>
        /// Login endpoint to get JWT token
        /// </summary>
        /// <param name="request">Login request containing username and password</param>
        /// <returns>JWT token if login successful</returns>
        [HttpPost("login")]
        public ActionResult<object> Login([FromBody] LoginRequest request)
        {
            try
            {
                _logger.LogInformation("Login attempt for username: {Username}", request.Username);

                // Simple authentication - in real app, you'd verify password hash
                var users = _userRepository.GetAllUsers();
                var user = users.FirstOrDefault(u => u.Username == request.Username);

                if (user == null)
                {
                    _logger.LogWarning("Login failed: User not found - {Username}", request.Username);
                    return Unauthorized("Invalid username or password");
                }

                // For demo purposes, accept any password
                // In production, verify password hash
                if (string.IsNullOrEmpty(request.Password))
                {
                    _logger.LogWarning("Login failed: Empty password for user - {Username}", request.Username);
                    return Unauthorized("Invalid username or password");
                }

                var token = _authService.GenerateJwtToken(user);
                _logger.LogInformation("Login successful for user: {Username}", request.Username);

                return Ok(new
                {
                    Token = token,
                    User = new
                    {
                        user.Id,
                        user.Username,
                        user.Email,
                        user.Role
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during login for username: {Username}", request.Username);
                return StatusCode(500, "An error occurred while processing your request");
            }
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}

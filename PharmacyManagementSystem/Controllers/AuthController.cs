using System.Threading.Tasks; //used to use taks, without this async wont work.
using Microsoft.AspNetCore.Authorization;//protects end points : only logged-in users allowed
using Microsoft.AspNetCore.Mvc; //ControllerBase, IActionResult, [HttpPost], [HttpGet]
using PharmacyManagementSystem.DTOs; // used to import DTOs and used to recive data from users safely
using PharmacyManagementSystem.Interfaces; //this gives accesss to interface IAuthServices

namespace PharmacyManagementSystem.Controllers //Helps avoid naming conflicts
{   //Controller Declaration
    // [ApiController] applies automatic validation rules to our DTOs.
    // [Route] sets the base URL for this controller to "api/Auth".
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService; // Dependecy Injection - bridge to logic

        // Constructor Injection: The .NET DI Container automatically gives us the AuthService.
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST: api/Auth/register
        // Used to create a new user account.
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            // The Controller doesn't write to the database. It delegates business logic to the Service Layer.
            var user = await _authService.Register(dto); //calling via inteface -- this calles service layer
            return Ok(user); //200Ok
        }

        // POST: api/Auth/login
        // Verifies credentials and generates a JWT Token.
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var token = await _authService.Login(dto);
            return Ok(new { Token = token }); // Returns JSON like: { "token": "eyJhb..." }
        }

        // GET: api/Auth/profile
        // [Authorize] means this endpoint is locked. You MUST include a valid JWT token in the request header to enter.
        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            // We extract the User ID straight out of the encrypted claims embedded in the JWT Token.
            // This guarantees a user can only view their own profile, not someone else's.
            var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value; //Extracting user from JWT token
            if (int.TryParse(userIdStr, out int userId)) //Prevents crash if invalid
            {
                var profile = await _authService.GetProfile(userId); // featching profile
                return Ok(profile);
            }
            return Unauthorized();
        }
    }
}

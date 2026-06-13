using System;
using System.Threading.Tasks;
using PharmacyManagementSystem.DTOs;
using PharmacyManagementSystem.Helpers;
using PharmacyManagementSystem.Interfaces;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly JwtHelper _jwtHelper;

        public AuthService(IUserRepository userRepository, JwtHelper jwtHelper)
        {
            _userRepository = userRepository;
            _jwtHelper = jwtHelper;
        }

        public async Task<UserDto> GetProfile(int userId)
        {
            var user = await _userRepository.GetById(userId);
            if (user == null) throw new System.Collections.Generic.KeyNotFoundException("User not found");

            return new UserDto
            {
                UserId = user.UserId,
                Name = user.Name,
                Email = user.Email,
                Contact = user.Contact,
                Role = user.Role.ToString()
            };
        }

        public async Task<string> Login(LoginDto dto)
        {
            var user = await _userRepository.FindByEmail(dto.Email);
            if (user == null)
            {
                throw new UnauthorizedAccessException("Invalid credentials");
            }

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Invalid credentials");
            }

            return _jwtHelper.GenerateToken(user);
        }

        public async Task<UserDto> Register(RegisterDto dto)
        {
            if (await _userRepository.Exists(dto.Email))
            {
                throw new InvalidOperationException("Email already registered");
            }

            if (dto.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException("Forbidden: Admin registration is not allowed via the API.");
            }

            // Force registration to Doctor role only as per requirements
            var role = UserRole.Doctor;

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Contact = dto.Contact,
                Role = role,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            await _userRepository.Add(user);

            return new UserDto
            {
                UserId = user.UserId,
                Name = user.Name,
                Email = user.Email,
                Contact = user.Contact,
                Role = user.Role.ToString()
            };
        }
    }
}

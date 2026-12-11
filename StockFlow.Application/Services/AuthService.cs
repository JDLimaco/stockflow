using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StockFlow.Application.DTOs.Auth;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StockFlow.Application.Services
{
    public class AuthService
    {
        private readonly IAuthRepository _repository;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _configuration;

        public AuthService(
            IAuthRepository repository,
            IPasswordHasher<User> passwordHasher,
            IConfiguration configuration)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            // 1. Buscar usuario
            var user = await _repository.GetByUserNameAsync(
                request.UserName.Trim());

            if (user == null)
            {
                throw new UnauthorizedAccessException(
                    "Usuario o contraseña incorrectos."
                );
            }

            // 2. Validar contraseña
            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException(
                    "Usuario o contraseña incorrectos."
                );

            }

            // 3. Obtener configuración JWT
            var key = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT Key no configurada.");

            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];

            if (string.IsNullOrWhiteSpace(issuer) ||
                string.IsNullOrWhiteSpace(audience))
                throw new InvalidOperationException(
                    "Issuer o Audience no configurados.");

            int.TryParse(
                _configuration["Jwt:ExpiresMinutes"],
                out int expiresMinutes);

            if (expiresMinutes <= 0)
            {
                expiresMinutes = 60;
            }

            // 4. Crear Claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            // 5. Crear clave de firma
            var securityKey = new SymmetricSecurityKey(
                Convert.FromBase64String(key));

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);

            // 6. Generar token
            var expiresAt = DateTime.UtcNow.AddMinutes(expiresMinutes);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            // 7. Devolver respuesta
            return new LoginResponse
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                UserName = user.UserName,
                Role = user.Role.ToString(),
                ExpiresAt = expiresAt
            };
        }
    }
}

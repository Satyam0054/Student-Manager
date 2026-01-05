using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StudentManager.DAL.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StudentManager.BLL.Models.Security
{
    public class JwtService
    {
        private readonly IConfiguration _config;

        public JwtService(IConfiguration config)
        {
            _config = config;
        }

        public string GenerateToken(Users user, string role)
        {
            var jwtSettings = _config.GetSection("JwtSettings");
            var secretKey = jwtSettings["Key"];

            // Safety check: ensure key exists to prevent critical runtime errors
            if (string.IsNullOrEmpty(secretKey))
            {
                throw new Exception("JWT Key is missing in appsettings.json");
            }

            var key = Encoding.UTF8.GetBytes(secretKey);

            // Create claims: pieces of data embedded inside the token
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName ?? "User"),
                new Claim(ClaimTypes.Email, user.Email),
                
                // CRITICAL: This "Role" claim is used by [Authorize] attributes and frontend guards
                new Claim(ClaimTypes.Role, role),
                
                // Custom claim: Dynamically stores either StudentID or FacultyID based on the role
                new Claim("ProfileID", (role == "Student" ? user.StudentID : user.FacultyID).ToString() ?? "0")
            };

            // Defines token configuration: Claims, Expiry, and Signing Key
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(2), // Sets token validity duration to 2 hours
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            // Serializes the token object into a string for the HTTP response
            return tokenHandler.WriteToken(token);
        }
    }
}
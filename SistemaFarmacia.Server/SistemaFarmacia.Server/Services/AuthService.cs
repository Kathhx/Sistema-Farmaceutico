using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using SistemaFarmacia.Server.Data;
using SistemaFarmacia.Server.DTOs;
using System.Configuration;

namespace SistemaFarmacia.Server.Services
{
    public class AuthService
    {
        private readonly UsuarioService _usuarioService;
        private readonly string _jwtSecret;
        private readonly int _jwtExpirationMinutes;

        public AuthService()
        {
            _usuarioService = new UsuarioService();
            _jwtSecret = ConfigurationManager.AppSettings["JWTSecret"];
            _jwtExpirationMinutes = int.Parse(ConfigurationManager.AppSettings["JWTExpirationMinutes"]);
        }

        public AuthResponseDTO Login(LoginDTO loginDto)
        {
            var usuario = _usuarioService.GetUsuarioByEmail(loginDto.Email);
            
            if (usuario == null || !_usuarioService.ValidatePassword(loginDto.Contrasena, usuario.Contrasena))
            {
                return null;
            }

            var token = GenerateJwtToken(usuario);
            var expiration = DateTime.UtcNow.AddMinutes(_jwtExpirationMinutes);

            return new AuthResponseDTO
            {
                Token = token,
                Usuario = new UsuarioDTO
                {
                    IdUsuario = usuario.IdUsuario,
                    IdRol = usuario.IdRol,
                    NombreUsuario = usuario.NombreUsuario,
                    Email = usuario.Email,
                    Activo = usuario.Activo,
                    FechaCreacion = usuario.FechaCreacion,
                    NombreRol = usuario.NombreRol
                },
                Expiration = expiration
            };
        }

        public bool ValidateToken(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_jwtSecret);

                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public ClaimsPrincipal GetPrincipalFromToken(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_jwtSecret);

                var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                return principal;
            }
            catch
            {
                return null;
            }
        }

        private string GenerateJwtToken(UsuarioDTO usuario)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSecret);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name, usuario.NombreUsuario),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.NombreRol),
                new Claim("IdRol", usuario.IdRol.ToString())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_jwtExpirationMinutes),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using SistemaFarmacia.Server.Data;
using SistemaFarmacia.Server.DTOs;

namespace SistemaFarmacia.Server.Services
{
    public class UsuarioService
    {
        private readonly DatabaseContext _dbContext;

        public UsuarioService()
        {
            _dbContext = new DatabaseContext();
        }

        public int CreateUsuario(UsuarioCreateDTO usuarioDto)
        {
            using (var command = _dbContext.CreateCommand("sp_InsertUsuario"))
            {
                command.Parameters.AddWithValue("@IdRol", usuarioDto.IdRol);
                command.Parameters.AddWithValue("@NombreUsuario", usuarioDto.NombreUsuario);
                command.Parameters.AddWithValue("@Email", usuarioDto.Email);
                command.Parameters.AddWithValue("@Contrasena", HashPassword(usuarioDto.Contrasena));
                command.Parameters.AddWithValue("@Activo", true);

                var result = command.ExecuteScalar();
                return Convert.ToInt32(result);
            }
        }

        public bool UpdateUsuario(UsuarioUpdateDTO usuarioDto)
        {
            using (var command = _dbContext.CreateCommand("sp_UpdateUsuario"))
            {
                command.Parameters.AddWithValue("@IdUsuario", usuarioDto.IdUsuario);
                command.Parameters.AddWithValue("@IdRol", usuarioDto.IdRol);
                command.Parameters.AddWithValue("@NombreUsuario", usuarioDto.NombreUsuario);
                command.Parameters.AddWithValue("@Email", usuarioDto.Email);
                
                if (!string.IsNullOrEmpty(usuarioDto.Contrasena))
                {
                    command.Parameters.AddWithValue("@Contrasena", HashPassword(usuarioDto.Contrasena));
                }
                
                command.Parameters.AddWithValue("@Activo", usuarioDto.Activo);

                var rowsAffected = command.ExecuteScalar();
                return Convert.ToInt32(rowsAffected) > 0;
            }
        }

        public bool DeleteUsuario(int idUsuario)
        {
            using (var command = _dbContext.CreateCommand("sp_DeleteUsuario"))
            {
                command.Parameters.AddWithValue("@IdUsuario", idUsuario);
                var rowsAffected = command.ExecuteScalar();
                return Convert.ToInt32(rowsAffected) > 0;
            }
        }

        public UsuarioDTO GetUsuarioById(int idUsuario)
        {
            using (var command = _dbContext.CreateCommand("sp_GetUsuarioById"))
            {
                command.Parameters.AddWithValue("@IdUsuario", idUsuario);
                
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapUsuarioFromReader(reader);
                    }
                }
            }
            return null;
        }

        public UsuarioDTO GetUsuarioByEmail(string email)
        {
            using (var command = _dbContext.CreateCommand("sp_GetUsuarioByEmail"))
            {
                command.Parameters.AddWithValue("@Email", email);
                
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapUsuarioFromReader(reader);
                    }
                }
            }
            return null;
        }

        public List<UsuarioDTO> GetUsuarios()
        {
            var usuarios = new List<UsuarioDTO>();
            
            using (var command = _dbContext.CreateCommand("sp_GetUsuarios"))
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        usuarios.Add(MapUsuarioFromReader(reader));
                    }
                }
            }
            return usuarios;
        }

        public bool ValidatePassword(string password, string hashedPassword)
        {
            return HashPassword(password) == hashedPassword;
        }

        private string HashPassword(string password)
        {
            // Implementación básica de hash - en producción usar BCrypt o similar
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private UsuarioDTO MapUsuarioFromReader(SqlDataReader reader)
        {
            return new UsuarioDTO
            {
                IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
                IdRol = Convert.ToInt32(reader["IdRol"]),
                NombreUsuario = reader["NombreUsuario"].ToString(),
                Email = reader["Email"].ToString(),
                Contrasena = reader["Contrasena"].ToString(),
                Activo = Convert.ToBoolean(reader["Activo"]),
                FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]),
                NombreRol = reader["NombreRol"].ToString()
            };
        }
    }
}

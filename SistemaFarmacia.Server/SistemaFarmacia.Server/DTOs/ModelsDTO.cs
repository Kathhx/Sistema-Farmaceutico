using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SistemaFarmacia.Server.DTOs
{
    // DTOs para Usuarios
    public class UsuarioDTO
    {
        public int IdUsuario { get; set; }
        public int IdRol { get; set; }
        public string NombreUsuario { get; set; }
        public string Email { get; set; }
        public string Contrasena { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string NombreRol { get; set; }
    }

    public class UsuarioCreateDTO
    {
        [Required]
        public int IdRol { get; set; }
        [Required]
        [StringLength(50)]
        public string NombreUsuario { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Contrasena { get; set; }
    }

    public class UsuarioUpdateDTO
    {
        [Required]
        public int IdUsuario { get; set; }
        public int IdRol { get; set; }
        [StringLength(50)]
        public string NombreUsuario { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [StringLength(100, MinimumLength = 6)]
        public string Contrasena { get; set; }
        public bool? Activo { get; set; }
    }

    // DTOs para Roles
    public class RolDTO
    {
        public int IdRol { get; set; }
        public string NombreRol { get; set; }
        public string Descripcion { get; set; }
        public bool Activo { get; set; }
    }

    // DTOs para Productos
    public class ProductoDTO
    {
        public int IdProducto { get; set; }
        public int IdTipo { get; set; }
        public int? IdMarca { get; set; }
        public string NombreProducto { get; set; }
        public string Descripcion { get; set; }
        public bool RequiereReceta { get; set; }
        public string NombreTipo { get; set; }
        public string NombreMarca { get; set; }
    }

    public class ProductoCreateDTO
    {
        [Required]
        public int IdTipo { get; set; }
        public int? IdMarca { get; set; }
        [Required]
        [StringLength(200)]
        public string NombreProducto { get; set; }
        public string Descripcion { get; set; }
        public bool RequiereReceta { get; set; }
    }

    // DTOs para Pedidos
    public class PedidoDTO
    {
        public int IdPedido { get; set; }
        public int IdCliente { get; set; }
        public int IdEmpleado { get; set; }
        public DateTime FechaPedido { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; }
        public string NombreCliente { get; set; }
        public string NombreEmpleado { get; set; }
    }

    // DTOs para Reportes
    public class ReporteVentasDTO
    {
        public string Mes { get; set; }
        public decimal TotalVentas { get; set; }
        public int CantidadPedidos { get; set; }
    }

    public class ReporteProductosVendidosDTO
    {
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public int CantidadVendida { get; set; }
        public decimal TotalVentas { get; set; }
    }

    public class ReporteClientesFrecuentesDTO
    {
        public int IdCliente { get; set; }
        public string NombreCliente { get; set; }
        public int CantidadPedidos { get; set; }
        public decimal TotalCompras { get; set; }
    }

    // DTOs para Autenticación
    public class LoginDTO
    {
        [Required]
        public string Email { get; set; }
        [Required]
        public string Contrasena { get; set; }
    }

    public class AuthResponseDTO
    {
        public string Token { get; set; }
        public UsuarioDTO Usuario { get; set; }
        public DateTime Expiration { get; set; }
    }

    // DTOs para Dashboard
    public class DashboardStatsDTO
    {
        public int TotalUsuarios { get; set; }
        public int TotalProductos { get; set; }
        public int TotalPedidos { get; set; }
        public decimal TotalVentas { get; set; }
        public int PedidosPendientes { get; set; }
        public int ProductosStockBajo { get; set; }
    }
}

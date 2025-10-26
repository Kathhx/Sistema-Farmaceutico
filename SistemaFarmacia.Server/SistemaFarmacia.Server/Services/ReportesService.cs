using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using SistemaFarmacia.Server.Data;
using SistemaFarmacia.Server.DTOs;

namespace SistemaFarmacia.Server.Services
{
    public class ReportesService
    {
        private readonly DatabaseContext _dbContext;

        public ReportesService()
        {
            _dbContext = new DatabaseContext();
        }

        public List<ReporteVentasDTO> GetVentasPorMes()
        {
            var reportes = new List<ReporteVentasDTO>();
            
            using (var command = _dbContext.CreateCommand("sp_GetVentasPorMes"))
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reportes.Add(new ReporteVentasDTO
                        {
                            Mes = reader.GetString("Mes"),
                            TotalVentas = reader.GetDecimal("TotalVentas"),
                            CantidadPedidos = reader.GetInt32("CantidadPedidos")
                        });
                    }
                }
            }
            return reportes;
        }

        public List<ReporteProductosVendidosDTO> GetProductosMasVendidos()
        {
            var reportes = new List<ReporteProductosVendidosDTO>();
            
            using (var command = _dbContext.CreateCommand("sp_GetProductosMasVendidos"))
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reportes.Add(new ReporteProductosVendidosDTO
                        {
                            IdProducto = reader.GetInt32("IdProducto"),
                            NombreProducto = reader.GetString("NombreProducto"),
                            CantidadVendida = reader.GetInt32("CantidadVendida"),
                            TotalVentas = reader.GetDecimal("TotalVentas")
                        });
                    }
                }
            }
            return reportes;
        }

        public List<ReporteClientesFrecuentesDTO> GetClientesFrecuentes()
        {
            var reportes = new List<ReporteClientesFrecuentesDTO>();
            
            using (var command = _dbContext.CreateCommand("sp_GetClientesFrecuentes"))
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reportes.Add(new ReporteClientesFrecuentesDTO
                        {
                            IdCliente = reader.GetInt32("IdCliente"),
                            NombreCliente = reader.GetString("NombreCliente"),
                            CantidadPedidos = reader.GetInt32("CantidadPedidos"),
                            TotalCompras = reader.GetDecimal("TotalCompras")
                        });
                    }
                }
            }
            return reportes;
        }

        public DashboardStatsDTO GetDashboardStats()
        {
            using (var command = _dbContext.CreateCommand("sp_GetDashboardStats"))
            {
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new DashboardStatsDTO
                        {
                            TotalUsuarios = reader.GetInt32("TotalUsuarios"),
                            TotalProductos = reader.GetInt32("TotalProductos"),
                            TotalPedidos = reader.GetInt32("TotalPedidos"),
                            TotalVentas = reader.GetDecimal("TotalVentas"),
                            PedidosPendientes = reader.GetInt32("PedidosPendientes"),
                            ProductosStockBajo = reader.GetInt32("ProductosStockBajo")
                        };
                    }
                }
            }
            return new DashboardStatsDTO();
        }
    }
}

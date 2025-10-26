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
                            Mes = reader["Mes"].ToString(),
                            TotalVentas = Convert.ToDecimal(reader["TotalVentas"]),
                            CantidadPedidos = Convert.ToInt32(reader["CantidadPedidos"])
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
                            IdProducto = Convert.ToInt32(reader["IdProducto"]),
                            NombreProducto = reader["NombreProducto"].ToString(),
                            CantidadVendida = Convert.ToInt32(reader["CantidadVendida"]),
                            TotalVentas = Convert.ToDecimal(reader["TotalVentas"])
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
                            IdCliente = Convert.ToInt32(reader["IdCliente"]),
                            NombreCliente = reader["NombreCliente"].ToString(),
                            CantidadPedidos = Convert.ToInt32(reader["CantidadPedidos"]),
                            TotalCompras = Convert.ToDecimal(reader["TotalCompras"])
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
                            TotalUsuarios = Convert.ToInt32(reader["TotalUsuarios"]),
                            TotalProductos = Convert.ToInt32(reader["TotalProductos"]),
                            TotalPedidos = Convert.ToInt32(reader["TotalPedidos"]),
                            TotalVentas = Convert.ToDecimal(reader["TotalVentas"]),
                            PedidosPendientes = Convert.ToInt32(reader["PedidosPendientes"]),
                            ProductosStockBajo = Convert.ToInt32(reader["ProductosStockBajo"])
                        };
                    }
                }
            }
            return new DashboardStatsDTO();
        }
    }
}

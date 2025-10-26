using System;
using System.Collections.Generic;
using System.Web.Http;
using SistemaFarmacia.Server.DTOs;
using SistemaFarmacia.Server.Services;

namespace SistemaFarmacia.Server.Controllers
{
    [RoutePrefix("api/reportes")]
    public class ReportesController : ApiController
    {
        private readonly ReportesService _reportesService;

        public ReportesController()
        {
            _reportesService = new ReportesService();
        }

        [HttpGet]
        [Route("ventas-por-mes")]
        public IHttpActionResult GetVentasPorMes()
        {
            try
            {
                var reportes = _reportesService.GetVentasPorMes();
                return Ok(reportes);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("productos-mas-vendidos")]
        public IHttpActionResult GetProductosMasVendidos()
        {
            try
            {
                var reportes = _reportesService.GetProductosMasVendidos();
                return Ok(reportes);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("clientes-frecuentes")]
        public IHttpActionResult GetClientesFrecuentes()
        {
            try
            {
                var reportes = _reportesService.GetClientesFrecuentes();
                return Ok(reportes);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("dashboard-stats")]
        public IHttpActionResult GetDashboardStats()
        {
            try
            {
                var stats = _reportesService.GetDashboardStats();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}

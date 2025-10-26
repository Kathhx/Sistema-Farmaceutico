using System;
using System.Collections.Generic;
using System.Web.Http;
using SistemaFarmacia.Server.DTOs;
using SistemaFarmacia.Server.Services;

namespace SistemaFarmacia.Server.Controllers
{
    [RoutePrefix("api/auth")]
    public class AuthController : ApiController
    {
        private readonly AuthService _authService;

        public AuthController()
        {
            _authService = new AuthService();
        }

        [HttpPost]
        [Route("login")]
        public IHttpActionResult Login([FromBody] LoginDTO loginDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var authResponse = _authService.Login(loginDto);
                
                if (authResponse == null)
                {
                    return Unauthorized();
                }

                return Ok(authResponse);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("validate")]
        public IHttpActionResult ValidateToken([FromBody] string token)
        {
            try
            {
                var isValid = _authService.ValidateToken(token);
                return Ok(new { IsValid = isValid });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Web.Http;
using SistemaFarmacia.Server.DTOs;
using SistemaFarmacia.Server.Services;

namespace SistemaFarmacia.Server.Controllers
{
    [RoutePrefix("api/usuarios")]
    public class UsuariosController : ApiController
    {
        private readonly UsuarioService _usuarioService;

        public UsuariosController()
        {
            _usuarioService = new UsuarioService();
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetUsuarios()
        {
            try
            {
                var usuarios = _usuarioService.GetUsuarios();
                return Ok(usuarios);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("{id}")]
        public IHttpActionResult GetUsuario(int id)
        {
            try
            {
                var usuario = _usuarioService.GetUsuarioById(id);
                
                if (usuario == null)
                {
                    return NotFound();
                }

                return Ok(usuario);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult CreateUsuario([FromBody] UsuarioCreateDTO usuarioDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var idUsuario = _usuarioService.CreateUsuario(usuarioDto);
                var usuario = _usuarioService.GetUsuarioById(idUsuario);

                return Created($"api/usuarios/{idUsuario}", usuario);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPut]
        [Route("{id}")]
        public IHttpActionResult UpdateUsuario(int id, [FromBody] UsuarioUpdateDTO usuarioDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                usuarioDto.IdUsuario = id;
                var success = _usuarioService.UpdateUsuario(usuarioDto);

                if (!success)
                {
                    return NotFound();
                }

                var usuario = _usuarioService.GetUsuarioById(id);
                return Ok(usuario);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpDelete]
        [Route("{id}")]
        public IHttpActionResult DeleteUsuario(int id)
        {
            try
            {
                var success = _usuarioService.DeleteUsuario(id);

                if (!success)
                {
                    return NotFound();
                }

                return Ok(new { message = "Usuario eliminado correctamente" });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}

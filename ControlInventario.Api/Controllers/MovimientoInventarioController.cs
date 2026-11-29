using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FluentValidation.Results;
using ControlInventario.Api.Security;
using ControlInventario.Core.DTOs;
using ControlInventario.Core.Security;
using ControlInventario.Services.Interfaces;
using ControlInventario.Services.Validators;

namespace ControlInventario.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovimientoInventarioController : ControllerBase
    {
        private readonly IMovimientoInventarioService _movimientoService;
        private readonly CrearMovimientoDtoValidator _crearValidator;
        private readonly RegistrarEntradaDtoValidator _entradaValidator;

        public MovimientoInventarioController(
            IMovimientoInventarioService movimientoService,
            CrearMovimientoDtoValidator crearValidator,
            RegistrarEntradaDtoValidator entradaValidator)
        {
            _movimientoService = movimientoService;
            _crearValidator = crearValidator;
            _entradaValidator = entradaValidator;
        }

        [HttpPost("/api/inventory/inbound")]
        [Authorize(Policy = RoleNames.ConsultaStockPolicy)]
        public async Task<IActionResult> RegistrarEntrada([FromBody] RegistrarEntradaDto entradaDto)
        {
            var usuarioId = UsuarioAutenticado.ObtenerId(User);
            var validacion = await _entradaValidator.ValidateAsync(entradaDto);
            if (!validacion.IsValid)
                return ResponderValidacionInvalida(validacion);

            var resultado = await _movimientoService.RegistrarEntradaAsync(entradaDto, usuarioId);

            return Ok(new
            {
                message = "Entrada de mercadería registrada correctamente.",
                movimientoId = resultado.Id,
                productoId = resultado.ProductoId,
                usuarioId = resultado.UsuarioId,
                tipoMovimiento = resultado.TipoMovimiento,
                motivo = resultado.Motivo,
                cantidadIngresada = resultado.Cantidad,
                stockResultante = resultado.StockResultante,
                observaciones = resultado.Observaciones,
                fechaRegistro = resultado.FechaRegistro
            });
        }

        [HttpPost]
        [Authorize(Policy = RoleNames.ConsultaStockPolicy)]
        public async Task<IActionResult> RegistrarMovimiento([FromBody] CrearMovimientoDto movimientoDto)
        {
            var usuarioId = UsuarioAutenticado.ObtenerId(User);
            var validacion = await _crearValidator.ValidateAsync(movimientoDto);
            if (!validacion.IsValid)
                return ResponderValidacionInvalida(validacion);

            var resultado = await _movimientoService.RegistrarMovimientoAsync(movimientoDto, usuarioId);

            return CreatedAtAction(nameof(GetMovimientoById), new { id = resultado.Id }, resultado);
        }

        [HttpGet("{id:int}")]
        [Authorize(Policy = RoleNames.AdministradorPolicy)]
        public async Task<IActionResult> GetMovimientoById(int id)
        {
            return Ok(await _movimientoService.ObtenerPorIdAsync(id));
        }

        private BadRequestObjectResult ResponderValidacionInvalida(ValidationResult validacion)
        {
            return BadRequest(new
            {
                message = "Error de validación",
                errors = validacion.Errors.Select(error => new
                {
                    field = error.PropertyName,
                    error = error.ErrorMessage
                })
            });
        }
    }
}

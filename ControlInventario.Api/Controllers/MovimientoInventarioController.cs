using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using FluentValidation.Results;
using ControlInventario.Api.Response;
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
        private readonly HistorialMovimientoFiltroDtoValidator _historialValidator;

        public MovimientoInventarioController(
            IMovimientoInventarioService movimientoService,
            CrearMovimientoDtoValidator crearValidator,
            RegistrarEntradaDtoValidator entradaValidator,
            HistorialMovimientoFiltroDtoValidator historialValidator)
        {
            _movimientoService = movimientoService;
            _crearValidator = crearValidator;
            _entradaValidator = entradaValidator;
            _historialValidator = historialValidator;
        }

        [HttpPost("/api/inventory/inbound")]
        [Authorize(Policy = RoleNames.ConsultaStockPolicy)]
        [ProducesResponseType<RegistrarEntradaRespuestaDto>(StatusCodes.Status200OK)]
        public async Task<IActionResult> RegistrarEntrada([FromBody] RegistrarEntradaDto entradaDto)
        {
            var usuarioId = UsuarioAutenticado.ObtenerId(User);
            var validacion = await _entradaValidator.ValidateAsync(entradaDto);
            if (!validacion.IsValid)
                return ResponderValidacionInvalida(validacion);

            var resultado = await _movimientoService.RegistrarEntradaAsync(entradaDto, usuarioId);

            return Ok(new RegistrarEntradaRespuestaDto(
                "Entrada de mercadería registrada correctamente.",
                resultado.Id,
                resultado.ProductoId,
                resultado.UsuarioId,
                resultado.TipoMovimiento,
                resultado.Motivo,
                resultado.Cantidad,
                resultado.StockResultante,
                resultado.Observaciones,
                resultado.FechaRegistro));
        }

        [HttpPost]
        [Authorize(Policy = RoleNames.ConsultaStockPolicy)]
        [ProducesResponseType<MovimientoInventarioDto>(StatusCodes.Status201Created)]
        public async Task<IActionResult> RegistrarMovimiento([FromBody] CrearMovimientoDto movimientoDto)
        {
            var usuarioId = UsuarioAutenticado.ObtenerId(User);
            var validacion = await _crearValidator.ValidateAsync(movimientoDto);
            if (!validacion.IsValid)
                return ResponderValidacionInvalida(validacion);

            var resultado = await _movimientoService.RegistrarMovimientoAsync(movimientoDto, usuarioId);

            return CreatedAtAction(nameof(GetMovimientoById), new { id = resultado.Id }, resultado);
        }

        [HttpGet("historial")]
        [Authorize(Policy = RoleNames.AdministradorPolicy)]
        [ProducesResponseType<ApiResponse<HistorialMovimientoRespuestaDto>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetHistorial(
            [FromQuery] HistorialMovimientoFiltroDto filtro, CancellationToken cancellationToken)
        {
            await _historialValidator.ValidateAndThrowAsync(filtro, cancellationToken);
            var resultado = await _movimientoService.ConsultarHistorialAsync(filtro, cancellationToken);

            return Ok(new ApiResponse<HistorialMovimientoRespuestaDto>(resultado));
        }

        [HttpGet("{id:int}")]
        [Authorize(Policy = RoleNames.AdministradorPolicy)]
        [ProducesResponseType<HistorialMovimientoDto>(StatusCodes.Status200OK)]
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

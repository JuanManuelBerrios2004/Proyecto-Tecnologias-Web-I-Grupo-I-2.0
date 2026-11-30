using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ControlInventario.Api.Response;
using ControlInventario.Api.Security;
using ControlInventario.Core.Security;
using ControlInventario.Core.DTOs;
using ControlInventario.Core.Entities;
using ControlInventario.Services.Interfaces;
using ControlInventario.Services.Validators;

namespace ControlInventario.Api.Controllers
{
    [Route("api/inventory")]
    [ApiController]
    [Authorize(Policy = RoleNames.ConsultaStockPolicy)]
    public class SalidaMercaderiaController : ControllerBase
    {
        private readonly ISalidaMercaderiaService _salidaService;
        private readonly IMapper _mapper;
        private readonly RegistrarSalidaDtoValidator _validator;

        public SalidaMercaderiaController(
            IMapper mapper,
            ISalidaMercaderiaService salidaService,
            RegistrarSalidaDtoValidator validator)
        {
            _salidaService = salidaService;
            _mapper = mapper;
            _validator = validator;
        }

        [HttpGet("exit/{productoId:int}")]
        [ProducesResponseType<ApiResponse<ProductoSalidaInfoDto>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProductoParaSalida(int productoId)
        {
            var producto = await _salidaService.ObtenerProductoParaSalidaAsync(productoId);
            var productoDto = _mapper.Map<ProductoSalidaInfoDto>(producto);

            var response = new ApiResponse<ProductoSalidaInfoDto>(productoDto);
            return Ok(response);
        }

        [HttpPost("exit")]
        [ProducesResponseType<ApiResponse<MovimientoInventarioDto>>(StatusCodes.Status201Created)]
        public async Task<IActionResult> RegistrarSalida([FromBody] RegistrarSalidaDto salidaDto)
        {
            var usuarioId = UsuarioAutenticado.ObtenerId(User);
            await _validator.ValidateAndThrowAsync(salidaDto);

            var salida = _mapper.Map<MovimientoInventario>(salidaDto);
            var registrada = await _salidaService.RegistrarSalidaAsync(salida, usuarioId);

            var resultDto = _mapper.Map<MovimientoInventarioDto>(registrada);

            var response = new ApiResponse<MovimientoInventarioDto>(resultDto);
            return CreatedAtAction(nameof(MovimientoInventarioController.GetMovimientoById),
                "MovimientoInventario", new { id = registrada.Id }, response);
        }
    }
}
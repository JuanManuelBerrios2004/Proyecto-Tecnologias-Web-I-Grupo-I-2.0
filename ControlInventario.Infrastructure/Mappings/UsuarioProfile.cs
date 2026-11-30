using AutoMapper;
using ControlInventario.Core.DTOs;
using ControlInventario.Core.Entities;

namespace ControlInventario.Infrastructure.Mappings
{
    public class UsuarioProfile : Profile
    {
        public UsuarioProfile()
        {
            CreateMap<Usuario, UsuarioDto>()
                .ForMember(dto => dto.Nombre, opt => opt.MapFrom(usuario => usuario.NombreCompleto))
                .ForMember(dto => dto.FechaCreacion, opt => opt.MapFrom(usuario => usuario.CreadoEn))
                .ReverseMap()
                .ForMember(usuario => usuario.CreadoEn, opt => opt.Ignore());
        }
    }
}
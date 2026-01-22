using AutoMapper;
using TSD.WPF.Models;

namespace TSD.WPF.Mapping;

/// <summary>
/// Perfil de AutoMapper para configurar mapeos entre modelos.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Persona -> CreatePersonaRequest
        CreateMap<Persona, CreatePersonaRequest>()
            .ForMember(dest => dest.Nombre, opt => opt.MapFrom(src => src.Nombre))
            .ForMember(dest => dest.ApellidoPaterno, opt => opt.MapFrom(src => src.ApellidoPaterno))
            .ForMember(dest => dest.ApellidoMaterno, opt => opt.MapFrom(src => src.ApellidoMaterno))
            .ForMember(dest => dest.Identificacion, opt => opt.MapFrom(src => src.Identificacion));

        // Persona -> UpdatePersonaRequest
        CreateMap<Persona, UpdatePersonaRequest>()
            .ForMember(dest => dest.Nombre, opt => opt.MapFrom(src => src.Nombre))
            .ForMember(dest => dest.ApellidoPaterno, opt => opt.MapFrom(src => src.ApellidoPaterno))
            .ForMember(dest => dest.ApellidoMaterno, opt => opt.MapFrom(src => src.ApellidoMaterno))
            .ForMember(dest => dest.Identificacion, opt => opt.MapFrom(src => src.Identificacion));

        // CreatePersonaRequest -> Persona (para preview)
        CreateMap<CreatePersonaRequest, Persona>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.NombreCompleto, opt => opt.MapFrom(src => 
                $"{src.Nombre} {src.ApellidoPaterno} {src.ApellidoMaterno}".Trim()))
            .ForMember(dest => dest.TotalFacturas, opt => opt.Ignore())
            .ForMember(dest => dest.TotalFacturacion, opt => opt.Ignore());

        // Factura -> CreateFacturaRequest
        CreateMap<Factura, CreateFacturaRequest>()
            .ForMember(dest => dest.Fecha, opt => opt.MapFrom(src => src.Fecha))
            .ForMember(dest => dest.Monto, opt => opt.MapFrom(src => src.Monto))
            .ForMember(dest => dest.PersonaId, opt => opt.MapFrom(src => src.PersonaId));

        // CreateFacturaRequest -> Factura (para preview)
        CreateMap<CreateFacturaRequest, Factura>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.PersonaNombreCompleto, opt => opt.Ignore());
    }
}

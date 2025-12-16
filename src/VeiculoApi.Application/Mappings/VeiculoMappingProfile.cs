using AutoMapper;
using VeiculoApi.Application.Commands;
using VeiculoApi.Application.DTOs;
using VeiculoApi.Domain.Entidades;

namespace VeiculoApi.Application.Mappings;

public class VeiculoMappingProfile : Profile
{
    public VeiculoMappingProfile()
    {
        CreateMap<AdicionarVeiculoCommand, Veiculo>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        CreateMap<AtualizarVeiculoCommand, Veiculo>();
        CreateMap<Veiculo, VeiculoResponse>();
    }
}

using AutoMapper;
using Domain.Entregas.Dto;
using Domain.Subscricoes;
using Domain.Subscricoes.Dto;

namespace Domain.Entregas;

public class EntregaMappingProfile : Profile
{
    public EntregaMappingProfile()
    {
        CreateMap<CreateEntregaDto, Entrega>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // Ignore Id as it is not provided in DTO
            .ForMember(dest => dest.SubscricaoId, opt => opt.Ignore()); // Ignore SubscricaoId if not included in DTO

        CreateMap<CreateProdutoQuantidadeDto, ProdutoQuantidade>();

        CreateMap<UpdateEntregaDto, Entrega>();
        CreateMap<UpdateProdutoQuantidadeDto, ProdutoQuantidade>()
            .ForMember(dest => dest.Produto, opt => opt.Ignore());
    }
}
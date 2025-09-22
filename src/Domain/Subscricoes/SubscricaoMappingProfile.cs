using AutoMapper;
using Domain.Subscricoes.Dto;

namespace Domain.Subscricoes;

public class SubscricaoMappingProfile : Profile
{
    public SubscricaoMappingProfile()
    {
        CreateMap<CreateSubscricaoDto, Subscricao>()
            .ForMember(dest => dest.Pagamentos, opt => opt.Ignore())
            .ForMember(dest => dest.Coprodutor, opt => opt.Ignore())
            .ForMember(dest => dest.Entregas, opt => opt.MapFrom(src => src.Entregas));
        
        CreateMap<CreateProdutoQuantidadeDto, ProdutoQuantidade>()
            .ForMember(dest => dest.Produto, opt => opt.Ignore());
    }
}
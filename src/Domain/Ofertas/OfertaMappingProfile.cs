using AutoMapper;
using Domain.Ofertas.Dto;

namespace Domain.Ofertas;

public class OfertaMappingProfile : Profile
{
    public OfertaMappingProfile()
    {
        CreateMap<CreateOfertaDto, Oferta>()
            .ForMember(dest => dest.Produtor, opt => opt.Ignore())
            .ForMember(dest => dest.PeriodoSubscricao, opt => opt.Ignore())
            .ForMember(dest => dest.Cabazes, opt => opt.MapFrom(src => src.Cabazes))
            .ForMember(dest => dest.Produtos, opt => opt.MapFrom(src => src.Produtos));
        
        CreateMap<CreateProdutoOfertaDto, ProdutoOferta>()
            .ForMember(dest => dest.Produto, opt => opt.Ignore());
        
        CreateMap<CreateCabazOfertaDto, CabazOferta>()
            .ForMember(dest => dest.Cabaz, opt => opt.Ignore());
    }
}
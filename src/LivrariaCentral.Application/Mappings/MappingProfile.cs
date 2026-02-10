using AutoMapper;
using LivrariaCentral.Application.DTOs;
using LivrariaCentral.Domain.Entities;

namespace LivrariaCentral.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Livro -> LivroDTO (Saída)
        CreateMap<Livro, LivroDTO>().ReverseMap();

        // LivroCreateDTO -> Livro (Entrada)
        CreateMap<LivroCreateDTO, Livro>();

        // Venda -> VendaDTO (Histórico)
        // Aqui usamos o "ForMember" para preencher o nome do livro vindo da navegação
        CreateMap<Venda, VendaDTO>()
            .ForMember(dest => dest.LivroTitulo, opt => opt.MapFrom(src => src.Livro != null ? src.Livro.Titulo : "Desconhecido"));
    }
}
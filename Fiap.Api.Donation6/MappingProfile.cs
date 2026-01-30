using AutoMapper;
using Fiap.Api.Donation6.Models;
using Fiap.Api.Donation6.ViewModel;

namespace Fiap.Api.Donation6
{
    public class MappingProfile : Profile
    {

        public MappingProfile()
        {

            CreateMap<UsuarioModel, UsuarioResponseVM>();

            CreateMap<LoginRequestVM, UsuarioModel>();
            CreateMap<UsuarioModel, LoginResponseVM>();


            CreateMap<ProdutoRequestVM, ProdutoModel>();

            CreateMap<ProdutoModel, ProdutoResponseVM>()
                .ForMember(
                    dest => dest.NomeCategoria,
                    opt => opt.MapFrom(source => source.Categoria == null ? string.Empty : source.Categoria.NomeCategoria)
                )
                .ForMember(
                    dest => dest.NomeUsuario,
                    opt => opt.MapFrom(source => source.Usuario == null ? string.Empty : source.Usuario.NomeUsuario)
                );


            CreateMap<TrocaRequestVM, TrocaModel>();


        }
    }
}

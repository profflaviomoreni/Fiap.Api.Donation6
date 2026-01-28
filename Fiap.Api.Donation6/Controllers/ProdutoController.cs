using Asp.Versioning;
using AutoMapper;
using Fiap.Api.Donation6.Data;
using Fiap.Api.Donation6.Models;
using Fiap.Api.Donation6.Repository;
using Fiap.Api.Donation6.Repository.Interfaces;
using Fiap.Api.Donation6.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Fiap.Api.Donation6.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0", Deprecated = true)]
    [ApiVersion("2.0")]
    [ApiVersion("3.0")]
    public class ProdutoController : ControllerBase
    {

        private readonly IProdutoRepository _produtoRepository;

        private readonly IMapper _mapper;

        public ProdutoController(DataContext dataContext, IMapper mapper)
        {
            _produtoRepository = new ProdutoRepository(dataContext);         
            _mapper = mapper;
        }


        [HttpGet]
        [ApiVersion("1.0", Deprecated = true)]
        public async Task<ActionResult<IList<ProdutoResponseVM>>> Get()
        {
            var produtos = await _produtoRepository.FindAllAsync() ?? new List<ProdutoModel>();
            var produtosVM = _mapper.Map<IList<ProdutoResponseVM>>(produtos);
            return Ok(produtosVM);
        }

        [HttpGet]
        [ApiVersion("2.0")]
        public async Task<ActionResult<ProdutoPaginadoResponseVM>> Get([FromQuery]int pagina = 0, [FromQuery] int tamanho = 5)
        {
            
            var apiVersion = HttpContext.GetRequestedApiVersion()?.ToString() ?? "2";

            var produtoResponse = new ProdutoPaginadoResponseVM();

            var totalProdutos = await _produtoRepository.Count();

            if (totalProdutos > 0) {
                
                var produtos = await _produtoRepository.FindAllAsync(pagina, tamanho) ?? new List<ProdutoModel>();

                var totalPaginas =  Convert.ToInt16( Math.Ceiling((double) totalProdutos / tamanho) );

                produtoResponse.TotalPaginas = totalPaginas;
                produtoResponse.TotalGeral = totalProdutos;
                produtoResponse.LinkAnterior = (pagina > 0) ? $"/api/v{apiVersion}/produto?pagina={pagina - 1}&tamanho={tamanho}" : string.Empty;
                produtoResponse.LinkProximo = (pagina < totalPaginas - 1 ) ? $"/api/v{apiVersion}/produto?pagina={pagina + 1}&tamanho={tamanho}" : string.Empty; ;

                produtoResponse.Produtos = _mapper.Map<IList<ProdutoResponseVM>>(produtos);

            }

            return Ok(produtoResponse);
        }

        [HttpGet]
        [ApiVersion("3.0")]
        public async Task<ActionResult<dynamic>> GetV3([FromQuery] int idRef = 0, [FromQuery] int tamanho = 5)
        {

            var apiVersion = HttpContext.GetRequestedApiVersion()?.ToString() ?? "3";

            var produtos = await _produtoRepository.FindAllByRefAsync(idRef, tamanho);
            var ultimo = produtos.LastOrDefault();

            var retorno = new
            {
                Proximo = $"/api/v{apiVersion}/produto?idRef={ultimo.ProdutoId}&tamanho={tamanho}",
                Produtos = _mapper.Map<IList<ProdutoResponseVM>>(produtos)
            };


            return Ok(retorno);
        }

    }
}

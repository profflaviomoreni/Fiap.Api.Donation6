using Fiap.Api.Donation6.Data;
using Fiap.Api.Donation6.Exceptions;
using Fiap.Api.Donation6.Models;
using Fiap.Api.Donation6.Repository;
using Fiap.Api.Donation6.Repository.Interfaces;

namespace Fiap.Api.Donation6.Services
{

    public interface ITrocaService
    {
        public Task<Guid> Trocar(TrocaModel trocaModel);
    }

    public class TrocaService : ITrocaService
    {

        private readonly IProdutoRepository _produtoRepository;

        private readonly ITrocaRepository _trocaRepository;

        public TrocaService(IProdutoRepository produtoRepository, ITrocaRepository trocaRepository)
        {
            _produtoRepository = produtoRepository;
            _trocaRepository = trocaRepository;
        }

        public async Task<Guid> Trocar(TrocaModel trocaModel)
        {

            var produtoMeu = await _produtoRepository.FindByIdAsync(trocaModel.ProdutoIdMeu);
            var produtoEscolhido = await _produtoRepository.FindByIdAsync(trocaModel.ProdutoIdEscolhido);


            if ( (produtoEscolhido == null) || (! produtoEscolhido.Disponivel) )
            {
                throw new ProdutoIndisponivelException("Produto escolhido não está mais disponível");
            }


            if ((produtoMeu == null) || (!produtoMeu.Disponivel))
            {
                throw new ProdutoIndisponivelException("O seu produto não está mais disponível");
            }

            if ( (produtoMeu.Valor / produtoEscolhido.Valor) < 0.9 )
            {
                throw new ProdutoValorInvalidoException("Os valores dos produtos não podem passar de 10% de diferença");
            }

            if (produtoMeu.Usuario.UsuarioId != trocaModel.UsuarioId)
            {
                throw new ProdutoUsuarioInvalidoException("Possível fraude, vc escolheu um produto que não pertence a você");
            }

            produtoMeu.Disponivel = false;
            await _produtoRepository.UpdateAsync(produtoMeu);

            produtoEscolhido.Disponivel = false;
            await _produtoRepository.UpdateAsync(produtoEscolhido);


            trocaModel.TrocaStatus = TrocaStatus.Iniciado;
            await _trocaRepository.Insert(trocaModel);

            return trocaModel.TrocaId;
        }
    }
}

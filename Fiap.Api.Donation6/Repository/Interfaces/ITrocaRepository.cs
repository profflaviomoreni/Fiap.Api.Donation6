using Fiap.Api.Donation6.Models;

namespace Fiap.Api.Donation6.Repository.Interfaces
{
    public interface ITrocaRepository
    {
        public Task<Guid> Insert(TrocaModel trocaModel);

        public Task<TrocaModel> FindById(Guid id);

    }
}

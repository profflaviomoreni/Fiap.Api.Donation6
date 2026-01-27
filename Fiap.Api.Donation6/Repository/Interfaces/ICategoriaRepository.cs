using Fiap.Api.Donation6.Models;

namespace Fiap.Api.Donation6.Repository.Interfaces
{
    public interface ICategoriaRepository
    {

        public Task<IList<CategoriaModel>> FindAll();
        public Task<CategoriaModel> FindById(int id);
        public Task<int> Insert(CategoriaModel categoriaModel);
        public Task Update(CategoriaModel categoriaModel);
        public Task Delete(int id);


    }
}

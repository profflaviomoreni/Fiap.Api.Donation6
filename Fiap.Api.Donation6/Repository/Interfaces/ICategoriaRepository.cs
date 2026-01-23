using Fiap.Api.Donation6.Models;

namespace Fiap.Api.Donation6.Repository.Interfaces
{
    public interface ICategoriaRepository
    {

        public IList<CategoriaModel> FindAll();
        public CategoriaModel FindById(int id);
        public int Insert(CategoriaModel categoriaModel);
        public void Update(CategoriaModel categoriaModel);
        public void Delete(int id);


    }
}

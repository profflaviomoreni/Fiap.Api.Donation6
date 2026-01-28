namespace Fiap.Api.Donation6.ViewModel
{
    public class ProdutoPaginadoResponseVM
    {

        public int TotalGeral { get; set; }

        public int TotalPaginas { get; set; }

        public string LinkProximo { get; set; }

        public string LinkAnterior { get; set; }


        public IList<ProdutoResponseVM> Produtos { get; set; }


    }
}

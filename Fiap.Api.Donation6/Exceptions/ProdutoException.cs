namespace Fiap.Api.Donation6.Exceptions
{
    public class ProdutoIndisponivelException : Exception
    {
        public ProdutoIndisponivelException(string message) : base(message) { }
    }

    public class ProdutoUsuarioInvalidoException : Exception
    {
        public ProdutoUsuarioInvalidoException(string message) : base(message) { }
    }

    public class ProdutoValorInvalidoException : Exception
    {
        public ProdutoValorInvalidoException(string message) : base(message) { }
    }
}

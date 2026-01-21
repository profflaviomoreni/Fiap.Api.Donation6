namespace Fiap.Api.Donation6.Models
{
    public class CategoriaModel
    {
        public int CategoriaId { get; set; }

        //[Required(ErrorMessage = "Nome da categoria é requerido")]
        //[MinLength(3, ErrorMessage = "Digite  no minimo 3 letras")]
        public string? NomeCategoria { get; set; }

        public string? Descricao { get; set; }

    }
}

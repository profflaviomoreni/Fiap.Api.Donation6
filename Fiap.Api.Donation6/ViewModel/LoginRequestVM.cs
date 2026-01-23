using System.ComponentModel.DataAnnotations;

namespace Fiap.Api.Donation6.ViewModel
{
    public class LoginRequestVM
    {

        [Required(ErrorMessage = "O email é requerido")]
        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        public string EmailUsuario { get; set; }

        [Required(ErrorMessage = "O campo senha é requerido")]
        public string Senha {  get; set; }

    }
}

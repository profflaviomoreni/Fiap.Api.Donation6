using Fiap.Api.Donation6.Models;
using Fiap.Api.Donation6.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fiap.Api.Donation6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {






        [HttpPost]
        [Route("Login")]
        public ActionResult<LoginResponseVM> Login(LoginRequestVM loginRequestVM)
        {

            if ( ModelState.IsValid)
            {
                // var usuario =  _usuarioRepository.FindByEmailAndSenha( email, senha);
                //if (usuario == null)
                //{
                //    return Unauthorized();
                //} else
                //{
                //    return Ok(usuario)
                //}

                var response = new LoginResponseVM();
                response.NomeUsuario = "Flavio";
                response.Token = "<< TOKEN HERE >>";


                return Ok(response);

            } else
            {
                return BadRequest(ModelState);
            }

        }

    }
}

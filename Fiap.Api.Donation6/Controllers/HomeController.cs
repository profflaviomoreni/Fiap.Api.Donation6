using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fiap.Api.Donation6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {

        [HttpGet]
        public string Consultar()
        {
            return "Consultar";
        }

        [HttpPost]
        public string Cadastrar()
        {
            return "Cadastrar";
        }

        [HttpPut]
        public string Alterar()
        {
            return "Alterar";
        }

        [HttpDelete]
        public string Deletar()
        {
            return "Deletar";
        }

    }
}

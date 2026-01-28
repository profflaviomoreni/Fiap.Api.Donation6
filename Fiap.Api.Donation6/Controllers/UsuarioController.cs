using AutoMapper;
using Fiap.Api.Donation6.Data;
using Fiap.Api.Donation6.Models;
using Fiap.Api.Donation6.Repository;
using Fiap.Api.Donation6.Repository.Interfaces;
using Fiap.Api.Donation6.Services;
using Fiap.Api.Donation6.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Fiap.Api.Donation6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarioRepository;

        private readonly AuthTokenService _authTokenService;

        private readonly IMapper _mapper;

        public UsuarioController(DataContext dataContext, IConfiguration configuration, IMapper mapper)
        {
            _usuarioRepository = new UsuarioRepository(dataContext);
            _authTokenService = new AuthTokenService(configuration);
            _mapper = mapper;
        }


        [HttpGet]
        public ActionResult<IList<UsuarioResponseVM>> GetAll()
        {
            var usuarios = _usuarioRepository.FindAll();

            //var listaUsuariosVM = new List<UsuarioResponseVM>();
            //foreach(var item in usuarios)
            //{
            //    var usuarioVM = new UsuarioResponseVM();
            //    usuarioVM.UsuarioId = item.UsuarioId;
            //    usuarioVM.NomeUsuario = item.NomeUsuario;
            //    usuarioVM.EmailUsuario = item.EmailUsuario;
            //    listaUsuariosVM.Add(usuarioVM);
            //}

            var listaUsuariosVM = _mapper.Map<IList<UsuarioResponseVM>>(usuarios);

            return Ok(listaUsuariosVM);
        }


        [HttpGet("{id}")]
        public ActionResult<UsuarioResponseVM> GetById(int id)
        {
            var usuarioModel = _usuarioRepository.FindById(id);
            if (usuarioModel == null)
                return NotFound();


            //var usuarioVM = new UsuarioResponseVM();
            //usuarioVM.UsuarioId = usuarioModel.UsuarioId;
            //usuarioVM.NomeUsuario = usuarioModel.NomeUsuario;
            //usuarioVM.EmailUsuario = usuarioModel.EmailUsuario;

            var usuarioVM = _mapper.Map<UsuarioResponseVM>(usuarioModel);

            return Ok(usuarioVM);
        }


        [HttpPost]
        public ActionResult<UsuarioModel> Post([FromBody] UsuarioModel usuarioModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var usuarioId = _usuarioRepository.Insert(usuarioModel);
            usuarioModel.UsuarioId = usuarioId;

            return CreatedAtAction(nameof(GetById), new { id = usuarioId }, usuarioModel);
        }


        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] UsuarioModel usuarioModel)
        {
            if (id != usuarioModel.UsuarioId)
                return BadRequest("ID da URL diferente do corpo da requisição.");

            _usuarioRepository.Update(usuarioModel);
            return NoContent();
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var usuario = _usuarioRepository.FindById(id);
            if (usuario == null)
                return NotFound();

            _usuarioRepository.Delete(id);
            return NoContent();
        }

        [HttpPost]
        [Route("Login")]
        public ActionResult<LoginResponseVM> Login([FromBody] LoginRequestVM loginRequest)
        {

            if (ModelState.IsValid)
            {
                var usuario = _usuarioRepository.FindByEmailAndSenha(loginRequest.EmailUsuario, loginRequest.Senha);

                if (usuario != null)
                {

                    var token = _authTokenService.GenerateToken(usuario.EmailUsuario, usuario.UsuarioId, usuario.Regra);

                    var loginResponse = new LoginResponseVM();
                    loginResponse.NomeUsuario = usuario.NomeUsuario;
                    loginResponse.Token = token;

                    return Ok(loginResponse);
                }
                else
                {
                    return Unauthorized();
                }

            }
            else
            {
                return BadRequest(ModelState);
            }

        }
    }
}

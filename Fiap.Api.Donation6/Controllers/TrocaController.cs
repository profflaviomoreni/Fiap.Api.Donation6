using AutoMapper;
using Fiap.Api.Donation6.Data;
using Fiap.Api.Donation6.Models;
using Fiap.Api.Donation6.Services;
using Fiap.Api.Donation6.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Fiap.Api.Donation6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TrocaController : ControllerBase
    {

        private readonly IMapper _mapper;

        private readonly ITrocaService _trocaService;

        public TrocaController(IMapper mapper, ITrocaService trocaService)
        {
            _mapper = mapper;
            _trocaService = trocaService;
        }


        
        [HttpPost]
        public async Task<ActionResult<Guid>> Post([FromBody] TrocaRequestVM trocaRequestViewModel)
        {
            try
            {
                var trocaModel = _mapper.Map<TrocaModel>(trocaRequestViewModel);
                trocaModel.UsuarioId = GetUserId();
                await _trocaService.Trocar(trocaModel);

                return Ok(trocaModel.TrocaId);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        


        private int GetUserId()
        {
            int userId = 0;

            var identity = HttpContext.User.Identity as ClaimsIdentity;
            if (identity != null)
            {
                var userIdIdentity = identity.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdIdentity != null && userIdIdentity.Value != null)
                {
                    userId = Int16.Parse(userIdIdentity.Value);
                }
            }

            return userId;
        }


    }
}

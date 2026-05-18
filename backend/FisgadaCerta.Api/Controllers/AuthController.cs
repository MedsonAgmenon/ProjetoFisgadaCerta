using System;
using System.Threading.Tasks;
using FisgadaCerta.Aplicacao.Interfaces;
using FisgadaCerta.Api.Models.Requisicao;
using FisgadaCerta.Api.Models.Resposta;
using FisgadaCerta.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace FisgadaCerta.Api.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioAplicacao _usuarioAplicacao;
        private readonly TokenService _tokenService;
        private readonly IConfiguration _configuration;

        public AuthController(
            IUsuarioAplicacao usuarioAplicacao,
            TokenService tokenService,
            IConfiguration configuration)
        {
            _usuarioAplicacao = usuarioAplicacao;
            _tokenService = tokenService;
            _configuration = configuration;
        }

        [HttpPost("Login")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResposta>> LoginAsync([FromBody] LoginRequisicao req)
        {
            var usuario = await _usuarioAplicacao.LoginAsync(req.Email, req.Senha);
            var token = _tokenService.GerarToken(usuario);
            var expiracaoHoras = double.Parse(_configuration["Jwt:ExpiracaoHoras"] ?? "8");

            return Ok(new LoginResposta
            {
                Token = token,
                TipoToken = "Bearer",
                Expiracao = DateTime.UtcNow.AddHours(expiracaoHoras),
                Usuario = new UsuarioResposta
                {
                    Id = usuario.Id,
                    Nome = usuario.Nome,
                    Email = usuario.Email,
                    TipoUsuario = usuario.TipoUsuario,
                    Ativo = usuario.Ativo,
                    DataCadastro = usuario.DataCadastro
                }
            });
        }
    }
}

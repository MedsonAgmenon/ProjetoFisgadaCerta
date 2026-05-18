using FisgadaCerta.Aplicacao.Interfaces;
using FisgadaCerta.Api.Models.Requisicao;
using FisgadaCerta.Api.Models.Resposta;
using FisgadaCerta.Dominio.Entidade;
using FisgadaCerta.Dominio.Enumeradores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace FisgadaCerta.Api.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    [Authorize]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioAplicacao _usuarioAplicacao;

        public UsuarioController(IUsuarioAplicacao usuarioAplicacao)
        {
            _usuarioAplicacao = usuarioAplicacao;
        }

        [HttpPost("Criar")]
        [AllowAnonymous]
        public async Task<ActionResult> CriarAsync([FromBody] UsuarioCriar req)
        {
            var usuario = new Usuario
            {
                Nome = req.Nome,
                Email = req.Email,
                Senha = req.Senha,
                TipoUsuario = TipoUsuario.Usuario,
                NivelPescador = req.NivelPescador
            };
            var id = await _usuarioAplicacao.CriarAsync(usuario);
            return Ok(new { id, mensagem = "Usuário criado com sucesso." });
        }

        [HttpPost("CriarAdministrador")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CriarAdministradorAsync([FromBody] UsuarioCriar req)
        {
            var usuario = new Usuario
            {
                Nome = req.Nome,
                Email = req.Email,
                Senha = req.Senha,
                TipoUsuario = TipoUsuario.Administrador
            };
            var id = await _usuarioAplicacao.CriarAsync(usuario);
            return Ok(new { id, mensagem = "Administrador criado com sucesso." });
        }

        [HttpGet("Obter/{usuarioId}")]
        public async Task<ActionResult> ObterAsync([FromRoute] int usuarioId)
        {
            var u = await _usuarioAplicacao.ObterAsync(usuarioId);
            return Ok(new UsuarioResposta
            {
                Id = u.Id, Nome = u.Nome, Email = u.Email,
                TipoUsuario = u.TipoUsuario, NivelPescador = u.NivelPescador,
                Ativo = u.Ativo, DataCadastro = u.DataCadastro
            });
        }

        [HttpPut("Atualizar/{usuarioId}")]
        public async Task<ActionResult> AtualizarAsync([FromRoute] int usuarioId, [FromBody] UsuarioAtualizar req)
        {
            var claimId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var isAdmin = User.IsInRole("Admin");

            if (claimId != usuarioId && !isAdmin)
                throw new UnauthorizedAccessException("Você só pode editar seu próprio perfil.");

            var usuario = new Usuario
            {
                Id = usuarioId,
                Nome = req.Nome,
                Email = req.Email,
                TipoUsuario = isAdmin ? req.TipoUsuario : TipoUsuario.Usuario,
                NivelPescador = req.NivelPescador
            };
            await _usuarioAplicacao.AtualizarAsync(usuario);
            return Ok(new { mensagem = "Usuário atualizado com sucesso." });
        }

        [HttpPut("AlterarSenha/{usuarioId}")]
        public async Task<ActionResult> AlterarSenhaAsync([FromRoute] int usuarioId, [FromBody] UsuarioAlterarSenha req)
        {
            var usuario = new Usuario { Id = usuarioId, Senha = req.Senha };
            await _usuarioAplicacao.AlterarSenhaAsync(usuario, req.SenhaAntiga);
            return Ok(new { mensagem = "Senha alterada com sucesso." });
        }

        [HttpDelete("Deletar/{usuarioId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeletarAsync([FromRoute] int usuarioId)
        {
            await _usuarioAplicacao.DeletarAsync(usuarioId);
            return Ok(new { mensagem = "Usuário desativado com sucesso." });
        }

        [HttpPut("Restaurar/{usuarioId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> RestaurarAsync([FromRoute] int usuarioId)
        {
            await _usuarioAplicacao.RestaurarAsync(usuarioId);
            return Ok(new { mensagem = "Usuário restaurado com sucesso." });
        }

        [HttpGet("Listar")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> ListarAsync([FromQuery] bool ativos = true)
        {
            var lista = await _usuarioAplicacao.ListarAsync(ativos);
            var resposta = lista.Select(u => new UsuarioResposta
            {
                Id = u.Id, Nome = u.Nome, Email = u.Email,
                TipoUsuario = u.TipoUsuario, NivelPescador = u.NivelPescador,
                Ativo = u.Ativo, DataCadastro = u.DataCadastro
            }).ToList();
            return Ok(resposta);
        }
    }
}

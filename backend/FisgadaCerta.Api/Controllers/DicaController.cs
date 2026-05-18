using FisgadaCerta.Aplicacao.Interfaces;
using FisgadaCerta.Api.Models.Requisicao;
using FisgadaCerta.Api.Models.Resposta;
using FisgadaCerta.Dominio.Entidade;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace FisgadaCerta.Api.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    [Authorize]
    public class DicaController : ControllerBase
    {
        private readonly IDicaAplicacao _dicaAplicacao;

        public DicaController(IDicaAplicacao dicaAplicacao)
        {
            _dicaAplicacao = dicaAplicacao;
        }

        [HttpPost("Criar")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CriarAsync([FromBody] DicaCriar req)
        {
            var dica = new Dica
            {
                Titulo = req.Titulo, Descricao = req.Descricao,
                UrlVideo = req.UrlVideo, Autor = req.Autor, Nivel = req.Nivel
            };
            var id = await _dicaAplicacao.CriarAsync(dica);
            return Ok(new { id, mensagem = "Dica criada com sucesso." });
        }

        [HttpGet("Obter/{dicaId}")]
        public async Task<ActionResult> ObterAsync([FromRoute] int dicaId)
        {
            var d = await _dicaAplicacao.ObterAsync(dicaId);
            return Ok(MapearResposta(d));
        }

        [HttpPut("Atualizar/{dicaId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> AtualizarAsync([FromRoute] int dicaId, [FromBody] DicaAtualizar req)
        {
            var dica = new Dica
            {
                Id = dicaId, Titulo = req.Titulo, Descricao = req.Descricao,
                UrlVideo = req.UrlVideo, Autor = req.Autor, Nivel = req.Nivel
            };
            await _dicaAplicacao.AtualizarAsync(dica);
            return Ok(new { mensagem = "Dica atualizada com sucesso." });
        }

        [HttpDelete("Deletar/{dicaId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeletarAsync([FromRoute] int dicaId)
        {
            await _dicaAplicacao.DeletarAsync(dicaId);
            return Ok(new { mensagem = "Dica removida com sucesso." });
        }

        [HttpGet("Listar")]
        public async Task<ActionResult> ListarAsync([FromQuery] int? nivel = null)
        {
            var lista = await _dicaAplicacao.ListarAsync(nivel);
            return Ok(lista.Select(MapearResposta).ToList());
        }

        private DicaResposta MapearResposta(Dica d) => new DicaResposta
        {
            Id = d.Id, Titulo = d.Titulo, Descricao = d.Descricao,
            UrlVideo = d.UrlVideo, Autor = d.Autor,
            Nivel = d.Nivel, DataPublicacao = d.DataPublicacao
        };
    }
}

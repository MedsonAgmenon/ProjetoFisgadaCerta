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
    public class PeixeNativoController : ControllerBase
    {
        private readonly IPeixeNativoAplicacao _peixeAplicacao;

        public PeixeNativoController(IPeixeNativoAplicacao peixeAplicacao)
        {
            _peixeAplicacao = peixeAplicacao;
        }

        [HttpPost("Criar")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CriarAsync([FromBody] PeixeCriar req)
        {
            var peixe = new PeixeNativo
            {
                Nome = req.Nome, NomeCientifico = req.NomeCientifico,
                Descricao = req.Descricao, HabitatDescricao = req.HabitatDescricao,
                Isca = req.Isca, MelhorHorario = req.MelhorHorario,
                MelhorEstacao = req.MelhorEstacao, PesoMedioKg = req.PesoMedioKg,
                ComprimentoMedioCm = req.ComprimentoMedioCm
            };
            var id = await _peixeAplicacao.CriarAsync(peixe);
            return Ok(new { id, mensagem = "Peixe cadastrado com sucesso." });
        }

        [HttpGet("Obter/{peixeId}")]
        public async Task<ActionResult> ObterAsync([FromRoute] int peixeId)
        {
            var p = await _peixeAplicacao.ObterAsync(peixeId);
            return Ok(MapearResposta(p));
        }

        [HttpPut("Atualizar/{peixeId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> AtualizarAsync([FromRoute] int peixeId, [FromBody] PeixeAtualizar req)
        {
            var peixe = new PeixeNativo
            {
                Id = peixeId, Nome = req.Nome, NomeCientifico = req.NomeCientifico,
                Descricao = req.Descricao, HabitatDescricao = req.HabitatDescricao,
                Isca = req.Isca, MelhorHorario = req.MelhorHorario,
                MelhorEstacao = req.MelhorEstacao, PesoMedioKg = req.PesoMedioKg,
                ComprimentoMedioCm = req.ComprimentoMedioCm
            };
            await _peixeAplicacao.AtualizarAsync(peixe);
            return Ok(new { mensagem = "Peixe atualizado com sucesso." });
        }

        [HttpDelete("Deletar/{peixeId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeletarAsync([FromRoute] int peixeId)
        {
            await _peixeAplicacao.DeletarAsync(peixeId);
            return Ok(new { mensagem = "Peixe removido com sucesso." });
        }

        [HttpGet("Listar")]
        public async Task<ActionResult> ListarAsync()
        {
            var lista = await _peixeAplicacao.ListarAsync();
            return Ok(lista.Select(MapearResposta).ToList());
        }

        private PeixeResposta MapearResposta(PeixeNativo p) => new PeixeResposta
        {
            Id = p.Id, Nome = p.Nome, NomeCientifico = p.NomeCientifico,
            Descricao = p.Descricao, HabitatDescricao = p.HabitatDescricao,
            Isca = p.Isca, MelhorHorario = p.MelhorHorario,
            MelhorEstacao = p.MelhorEstacao, PesoMedioKg = p.PesoMedioKg,
            ComprimentoMedioCm = p.ComprimentoMedioCm
        };
    }
}

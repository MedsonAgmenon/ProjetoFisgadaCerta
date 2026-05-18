using FisgadaCerta.Aplicacao.Interfaces;
using FisgadaCerta.Api.Models.Resposta;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace FisgadaCerta.Api.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    [Authorize]
    public class ClimaController : ControllerBase
    {
        private readonly ICondicaoClimaticaAplicacao _climaAplicacao;

        public ClimaController(ICondicaoClimaticaAplicacao climaAplicacao)
        {
            _climaAplicacao = climaAplicacao;
        }

        [HttpGet("PrevisaoSemana")]
        public async Task<ActionResult> PrevisaoSemanaAsync()
        {
            var lista = await _climaAplicacao.ObterPrevisaoSemanaAsync();
            var resposta = lista.Select(c => new CondicaoClimaticaResposta
            {
                Data = c.Data, TemperaturaMin = c.TemperaturaMin,
                TemperaturaMax = c.TemperaturaMax, Clima = c.Clima,
                UmidadePercent = c.UmidadePercent, VelocidadeVentoKmh = c.VelocidadeVentoKmh,
                FaseLua = c.FaseLua, MelhorHorarioPesca = c.MelhorHorarioPesca,
                OrientacaoPesca = c.OrientacaoPesca
            }).ToList();
            return Ok(resposta);
        }

        [HttpGet("Hoje")]
        public async Task<ActionResult> HojeAsync()
        {
            var c = await _climaAplicacao.ObterHojeAsync();
            return Ok(new CondicaoClimaticaResposta
            {
                Data = c.Data, TemperaturaMin = c.TemperaturaMin,
                TemperaturaMax = c.TemperaturaMax, Clima = c.Clima,
                UmidadePercent = c.UmidadePercent, VelocidadeVentoKmh = c.VelocidadeVentoKmh,
                FaseLua = c.FaseLua, MelhorHorarioPesca = c.MelhorHorarioPesca,
                OrientacaoPesca = c.OrientacaoPesca
            });
        }
    }
}

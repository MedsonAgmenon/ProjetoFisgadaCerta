using System.Collections.Generic;
using System.Threading.Tasks;
using FisgadaCerta.Dominio.Entidade;

namespace FisgadaCerta.Aplicacao.Interfaces
{
    public interface ICondicaoClimaticaAplicacao
    {
        Task<List<CondicaoClimatica>> ObterPrevisaoSemanaAsync();
        Task<CondicaoClimatica> ObterHojeAsync();
    }
}

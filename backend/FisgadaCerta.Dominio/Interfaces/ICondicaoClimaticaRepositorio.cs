using System.Collections.Generic;
using System.Threading.Tasks;
using FisgadaCerta.Dominio.Entidade;

namespace FisgadaCerta.Dominio.Interfaces
{
    public interface ICondicaoClimaticaRepositorio
    {
        Task<List<CondicaoClimatica>> ObterPrevisaoSemanaAsync();
        Task<CondicaoClimatica> ObterHojeAsync();
    }
}

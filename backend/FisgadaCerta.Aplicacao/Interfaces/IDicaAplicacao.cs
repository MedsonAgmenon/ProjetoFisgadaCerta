using System.Collections.Generic;
using System.Threading.Tasks;
using FisgadaCerta.Dominio.Entidade;

namespace FisgadaCerta.Aplicacao.Interfaces
{
    public interface IDicaAplicacao
    {
        Task<int> CriarAsync(Dica dica);
        Task<Dica> ObterAsync(int dicaId);
        Task AtualizarAsync(Dica dica);
        Task DeletarAsync(int dicaId);
        Task<List<Dica>> ListarAsync(int? nivel = null);
    }
}

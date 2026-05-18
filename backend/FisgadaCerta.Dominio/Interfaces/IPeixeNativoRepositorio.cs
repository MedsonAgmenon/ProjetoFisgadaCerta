using System.Collections.Generic;
using System.Threading.Tasks;
using FisgadaCerta.Dominio.Entidade;

namespace FisgadaCerta.Dominio.Interfaces
{
    public interface IPeixeNativoRepositorio
    {
        Task<int> CriarAsync(PeixeNativo peixe);
        Task<PeixeNativo> ObterAsync(int peixeId);
        Task AtualizarAsync(PeixeNativo peixe);
        Task DeletarAsync(int peixeId);
        Task<List<PeixeNativo>> ListarAsync();
    }
}

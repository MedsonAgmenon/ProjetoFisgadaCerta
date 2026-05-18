using System.Collections.Generic;
using System.Threading.Tasks;
using FisgadaCerta.Dominio.Entidade;

namespace FisgadaCerta.Dominio.Interfaces
{
    public interface IUsuarioRepositorio
    {
        Task<int> CriarAsync(Usuario usuario);
        Task<Usuario?> ObterAsync(int usuarioId);
        Task<Usuario?> ObterPorEmailAsync(string email);
        Task AtualizarAsync(Usuario usuario);
        Task DeletarAsync(int usuarioId);
        Task RestaurarAsync(int usuarioId);
        Task AlterarSenhaAsync(Usuario usuario, string senhaAntiga);
        Task<List<Usuario>> ListarAsync(bool ativos);
    }
}

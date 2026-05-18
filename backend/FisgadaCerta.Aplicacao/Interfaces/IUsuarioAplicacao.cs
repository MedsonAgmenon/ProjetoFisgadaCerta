using System.Collections.Generic;
using System.Threading.Tasks;
using FisgadaCerta.Dominio.Entidade;

namespace FisgadaCerta.Aplicacao.Interfaces
{
    public interface IUsuarioAplicacao
    {
        Task<int> CriarAsync(Usuario usuario);
        Task<Usuario> LoginAsync(string email, string senha);
        Task<Usuario> ObterAsync(int usuarioId);
        Task AtualizarAsync(Usuario usuario);
        Task DeletarAsync(int usuarioId);
        Task RestaurarAsync(int usuarioId);
        Task AlterarSenhaAsync(Usuario usuario, string senhaAntiga);
        Task<List<Usuario>> ListarAsync(bool ativos);
    }
}

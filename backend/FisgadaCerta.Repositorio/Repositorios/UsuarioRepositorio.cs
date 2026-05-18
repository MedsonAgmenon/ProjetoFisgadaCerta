using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Microsoft.EntityFrameworkCore;
using FisgadaCerta.Dominio.Entidade;
using FisgadaCerta.Dominio.Interfaces;
using FisgadaCerta.Repositorio.Contexto;

namespace FisgadaCerta.Repositorio.Repositorios
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly FisgadaCertaContexto _contexto;

        public UsuarioRepositorio(FisgadaCertaContexto contexto)
        {
            _contexto = contexto;
        }

        private async Task<IDbConnection> AbrirConexaoAsync()
        {
            var conexao = (DbConnection)_contexto.Database.GetDbConnection();
            if (conexao.State != ConnectionState.Open)
                await conexao.OpenAsync();
            return conexao;
        }

        public async Task<int> CriarAsync(Usuario usuario)
        {
            var conexao = await AbrirConexaoAsync();
            var novoId = await conexao.QuerySingleAsync<int>(
                "spCriarUsuario",
                new { usuario.Nome, usuario.Email, usuario.Senha, usuario.TipoUsuario, usuario.NivelPescador },
                commandType: CommandType.StoredProcedure);
            usuario.Id = novoId;
            return novoId;
        }

        public async Task<Usuario?> ObterAsync(int usuarioId)
        {
            var conexao = await AbrirConexaoAsync();
            return await conexao.QueryFirstOrDefaultAsync<Usuario>(
                "spObterUsuarioPorId",
                new { UsuarioId = usuarioId },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<Usuario?> ObterPorEmailAsync(string email)
        {
            var conexao = await AbrirConexaoAsync();
            return await conexao.QueryFirstOrDefaultAsync<Usuario>(
                "SELECT * FROM Usuarios WHERE Email = @Email AND Ativo = 1",
                new { Email = email });
        }

        public async Task AtualizarAsync(Usuario usuario)
        {
            var conexao = await AbrirConexaoAsync();
            await conexao.ExecuteAsync(
                "spAtualizarUsuario",
                new { UsuarioId = usuario.Id, usuario.Nome, usuario.Email, usuario.TipoUsuario, usuario.NivelPescador },
                commandType: CommandType.StoredProcedure);
        }

        public async Task DeletarAsync(int usuarioId)
        {
            var conexao = await AbrirConexaoAsync();
            await conexao.ExecuteAsync(
                "spDesativarUsuario",
                new { UsuarioId = usuarioId },
                commandType: CommandType.StoredProcedure);
        }

        public async Task RestaurarAsync(int usuarioId)
        {
            var conexao = await AbrirConexaoAsync();
            await conexao.ExecuteAsync(
                "spRestaurarUsuario",
                new { UsuarioId = usuarioId },
                commandType: CommandType.StoredProcedure);
        }

        public async Task AlterarSenhaAsync(Usuario usuario, string senhaAntiga)
        {
            var conexao = await AbrirConexaoAsync();
            await conexao.ExecuteAsync(
                "spAtualizarSenhaUsuario",
                new { UsuarioId = usuario.Id, NovaSenha = usuario.Senha },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<List<Usuario>> ListarAsync(bool ativos)
        {
            var conexao = await AbrirConexaoAsync();
            var view = ativos ? "vwUsuariosAtivos" : "vwUsuariosInativos";
            var resultado = await conexao.QueryAsync<Usuario>(
                $"SELECT * FROM {view} ORDER BY Nome");
            return resultado.ToList();
        }
    }
}

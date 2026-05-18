using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FisgadaCerta.Aplicacao.Interfaces;
using FisgadaCerta.Dominio.Entidade;
using FisgadaCerta.Dominio.Interfaces;

namespace FisgadaCerta.Aplicacao.Implementacoes
{
    public class UsuarioAplicacao : IUsuarioAplicacao
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;

        public UsuarioAplicacao(IUsuarioRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
        }

        public async Task<Usuario> LoginAsync(string email, string senha)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
                throw new InvalidOperationException("E-mail e senha são obrigatórios.");

            var usuario = await _usuarioRepositorio.ObterPorEmailAsync(email);
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(senha, usuario.Senha))
                throw new UnauthorizedAccessException("E-mail ou senha inválidos.");

            if (!usuario.Ativo)
                throw new UnauthorizedAccessException("Usuário inativo. Entre em contato com o administrador.");

            return usuario;
        }

        public async Task<int> CriarAsync(Usuario usuario)
        {
            var existente = await _usuarioRepositorio.ObterPorEmailAsync(usuario.Email);
            if (existente != null)
                throw new InvalidOperationException("Já existe um usuário com este e-mail.");

            usuario.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha);
            return await _usuarioRepositorio.CriarAsync(usuario);
        }

        public async Task<Usuario> ObterAsync(int usuarioId)
        {
            var usuario = await _usuarioRepositorio.ObterAsync(usuarioId);
            if (usuario == null) throw new KeyNotFoundException("Usuário não encontrado.");
            return usuario;
        }

        public async Task AtualizarAsync(Usuario usuario)
        {
            await _usuarioRepositorio.AtualizarAsync(usuario);
        }

        public async Task DeletarAsync(int usuarioId) =>
            await _usuarioRepositorio.DeletarAsync(usuarioId);

        public async Task RestaurarAsync(int usuarioId) =>
            await _usuarioRepositorio.RestaurarAsync(usuarioId);

        public async Task AlterarSenhaAsync(Usuario usuario, string senhaAntiga)
        {
            var usuarioAtual = await _usuarioRepositorio.ObterAsync(usuario.Id);
            if (usuarioAtual == null)
                throw new KeyNotFoundException("Usuário não encontrado.");

            if (!BCrypt.Net.BCrypt.Verify(senhaAntiga, usuarioAtual.Senha))
                throw new UnauthorizedAccessException("Senha antiga incorreta.");

            usuario.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha);
            await _usuarioRepositorio.AlterarSenhaAsync(usuario, senhaAntiga);
        }

        public async Task<List<Usuario>> ListarAsync(bool ativos) =>
            await _usuarioRepositorio.ListarAsync(ativos);
    }
}

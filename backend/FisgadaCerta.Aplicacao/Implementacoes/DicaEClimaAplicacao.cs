using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FisgadaCerta.Aplicacao.Interfaces;
using FisgadaCerta.Dominio.Entidade;
using FisgadaCerta.Dominio.Interfaces;

namespace FisgadaCerta.Aplicacao.Implementacoes
{
    public class DicaAplicacao : IDicaAplicacao
    {
        private readonly IDicaRepositorio _dicaRepositorio;

        public DicaAplicacao(IDicaRepositorio dicaRepositorio)
        {
            _dicaRepositorio = dicaRepositorio;
        }

        public async Task<int> CriarAsync(Dica dica)
        {
            if (string.IsNullOrWhiteSpace(dica.Titulo))
                throw new InvalidOperationException("Título da dica é obrigatório.");
            if (string.IsNullOrWhiteSpace(dica.Descricao))
                throw new InvalidOperationException("Descrição da dica é obrigatória.");
            return await _dicaRepositorio.CriarAsync(dica);
        }

        public async Task<Dica> ObterAsync(int dicaId)
        {
            var dica = await _dicaRepositorio.ObterAsync(dicaId);
            if (dica == null) throw new KeyNotFoundException("Dica não encontrada.");
            return dica;
        }

        public async Task AtualizarAsync(Dica dica)
        {
            if (string.IsNullOrWhiteSpace(dica.Titulo))
                throw new InvalidOperationException("Título da dica é obrigatório.");
            await _dicaRepositorio.AtualizarAsync(dica);
        }

        public async Task DeletarAsync(int dicaId) =>
            await _dicaRepositorio.DeletarAsync(dicaId);

        public async Task<List<Dica>> ListarAsync(int? nivel = null) =>
            await _dicaRepositorio.ListarAsync(nivel);
    }

    public class CondicaoClimaticaAplicacao : ICondicaoClimaticaAplicacao
    {
        private readonly ICondicaoClimaticaRepositorio _climaRepositorio;

        public CondicaoClimaticaAplicacao(ICondicaoClimaticaRepositorio climaRepositorio)
        {
            _climaRepositorio = climaRepositorio;
        }

        public async Task<List<CondicaoClimatica>> ObterPrevisaoSemanaAsync() =>
            await _climaRepositorio.ObterPrevisaoSemanaAsync();

        public async Task<CondicaoClimatica> ObterHojeAsync() =>
            await _climaRepositorio.ObterHojeAsync();
    }
}

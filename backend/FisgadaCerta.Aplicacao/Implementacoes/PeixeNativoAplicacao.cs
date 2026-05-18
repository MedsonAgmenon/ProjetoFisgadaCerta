using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FisgadaCerta.Aplicacao.Interfaces;
using FisgadaCerta.Dominio.Entidade;
using FisgadaCerta.Dominio.Interfaces;

namespace FisgadaCerta.Aplicacao.Implementacoes
{
    public class PeixeNativoAplicacao : IPeixeNativoAplicacao
    {
        private readonly IPeixeNativoRepositorio _peixeRepositorio;

        public PeixeNativoAplicacao(IPeixeNativoRepositorio peixeRepositorio)
        {
            _peixeRepositorio = peixeRepositorio;
        }

        public async Task<int> CriarAsync(PeixeNativo peixe)
        {
            if (string.IsNullOrWhiteSpace(peixe.Nome))
                throw new InvalidOperationException("Nome do peixe é obrigatório.");
            return await _peixeRepositorio.CriarAsync(peixe);
        }

        public async Task<PeixeNativo> ObterAsync(int peixeId)
        {
            var peixe = await _peixeRepositorio.ObterAsync(peixeId);
            if (peixe == null) throw new KeyNotFoundException("Peixe não encontrado.");
            return peixe;
        }

        public async Task AtualizarAsync(PeixeNativo peixe)
        {
            if (string.IsNullOrWhiteSpace(peixe.Nome))
                throw new InvalidOperationException("Nome do peixe é obrigatório.");
            await _peixeRepositorio.AtualizarAsync(peixe);
        }

        public async Task DeletarAsync(int peixeId) =>
            await _peixeRepositorio.DeletarAsync(peixeId);

        public async Task<List<PeixeNativo>> ListarAsync() =>
            await _peixeRepositorio.ListarAsync();
    }
}

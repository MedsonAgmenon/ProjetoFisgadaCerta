using System;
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
    public class PeixeNativoRepositorio : IPeixeNativoRepositorio
    {
        private readonly FisgadaCertaContexto _contexto;

        public PeixeNativoRepositorio(FisgadaCertaContexto contexto)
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

        // EF Core: garante o retorno do ID gerado pela coluna IDENTITY
        public async Task<int> CriarAsync(PeixeNativo peixe)
        {
            await _contexto.PeixesNativos.AddAsync(peixe);
            await _contexto.SaveChangesAsync();
            return peixe.Id;
        }

        // Stored Procedure: spObterPeixeNativoPorId
        public async Task<PeixeNativo> ObterAsync(int peixeId)
        {
            var conexao = await AbrirConexaoAsync();
            var peixe = await conexao.QueryFirstOrDefaultAsync<PeixeNativo>(
                "spObterPeixeNativoPorId",
                new { PeixeId = peixeId },
                commandType: CommandType.StoredProcedure);
            if (peixe == null) throw new Exception("Peixe não encontrado.");
            return peixe;
        }

        // Stored Procedure: spAtualizarPeixeNativo
        public async Task AtualizarAsync(PeixeNativo peixe)
        {
            var conexao = await AbrirConexaoAsync();
            await conexao.ExecuteAsync(
                "spAtualizarPeixeNativo",
                new
                {
                    PeixeId           = peixe.Id,
                    peixe.Nome,
                    peixe.NomeCientifico,
                    peixe.Descricao,
                    peixe.HabitatDescricao,
                    peixe.Isca,
                    peixe.MelhorHorario,
                    peixe.MelhorEstacao,
                    peixe.PesoMedioKg,
                    peixe.ComprimentoMedioCm
                },
                commandType: CommandType.StoredProcedure);
        }

        // Stored Procedure: spDeletarPeixeNativo
        public async Task DeletarAsync(int peixeId)
        {
            var conexao = await AbrirConexaoAsync();
            await conexao.ExecuteAsync(
                "spDeletarPeixeNativo",
                new { PeixeId = peixeId },
                commandType: CommandType.StoredProcedure);
        }

        // View: vwPeixesNativosAtivos
        // Função escalar disponível: SELECT dbo.fnObterNomePeixe(@PeixeId)
        public async Task<List<PeixeNativo>> ListarAsync()
        {
            var conexao = await AbrirConexaoAsync();
            var resultado = await conexao.QueryAsync<PeixeNativo>(
                "SELECT * FROM vwPeixesNativosAtivos ORDER BY Nome");
            return resultado.ToList();
        }
    }

    public class DicaRepositorio : IDicaRepositorio
    {
        private readonly FisgadaCertaContexto _contexto;

        public DicaRepositorio(FisgadaCertaContexto contexto)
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

        // EF Core: garante o retorno do ID gerado pela coluna IDENTITY
        public async Task<int> CriarAsync(Dica dica)
        {
            await _contexto.Dicas.AddAsync(dica);
            await _contexto.SaveChangesAsync();
            return dica.Id;
        }

        // Stored Procedure: spObterDicaPorId
        public async Task<Dica> ObterAsync(int dicaId)
        {
            var conexao = await AbrirConexaoAsync();
            var dica = await conexao.QueryFirstOrDefaultAsync<Dica>(
                "spObterDicaPorId",
                new { DicaId = dicaId },
                commandType: CommandType.StoredProcedure);
            if (dica == null) throw new Exception("Dica não encontrada.");
            return dica;
        }

        // Stored Procedure: spAtualizarDica
        public async Task AtualizarAsync(Dica dica)
        {
            var conexao = await AbrirConexaoAsync();
            await conexao.ExecuteAsync(
                "spAtualizarDica",
                new
                {
                    DicaId     = dica.Id,
                    dica.Titulo,
                    dica.Descricao,
                    dica.UrlVideo,
                    dica.Autor,
                    dica.Nivel
                },
                commandType: CommandType.StoredProcedure);
        }

        // Stored Procedure: spDeletarDica
        public async Task DeletarAsync(int dicaId)
        {
            var conexao = await AbrirConexaoAsync();
            await conexao.ExecuteAsync(
                "spDeletarDica",
                new { DicaId = dicaId },
                commandType: CommandType.StoredProcedure);
        }

        // Function (table-valued): dbo.fnObterDicasPorNivel — quando nível informado
        // View: vwDicasAtivas — quando nenhum nível informado
        public async Task<List<Dica>> ListarAsync(int? nivel = null)
        {
            var conexao = await AbrirConexaoAsync();

            if (nivel.HasValue)
            {
                var resultado = await conexao.QueryAsync<Dica>(
                    "SELECT * FROM dbo.fnObterDicasPorNivel(@Nivel) ORDER BY DataPublicacao DESC",
                    new { Nivel = nivel.Value });
                return resultado.ToList();
            }
            else
            {
                var resultado = await conexao.QueryAsync<Dica>(
                    "SELECT * FROM vwDicasAtivas ORDER BY DataPublicacao DESC");
                return resultado.ToList();
            }
        }
    }
}

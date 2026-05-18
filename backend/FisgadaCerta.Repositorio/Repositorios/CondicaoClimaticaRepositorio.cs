using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Microsoft.EntityFrameworkCore;
using FisgadaCerta.Dominio.Entidade;
using FisgadaCerta.Dominio.Enumeradores;
using FisgadaCerta.Dominio.Interfaces;
using FisgadaCerta.Repositorio.Contexto;

namespace FisgadaCerta.Repositorio.Repositorios
{
    public class CondicaoClimaticaRepositorio : ICondicaoClimaticaRepositorio
    {
        private readonly FisgadaCertaContexto _contexto;

        public CondicaoClimaticaRepositorio(FisgadaCertaContexto contexto)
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

        public async Task<List<CondicaoClimatica>> ObterPrevisaoSemanaAsync()
        {
            var conexao = await AbrirConexaoAsync();
            var dados = (await conexao.QueryAsync<CondicaoClimatica>(
                "spObterPrevisaoSemana",
                commandType: CommandType.StoredProcedure)).ToList();

            if (!dados.Any())
                dados = GerarPrevisaoSimulada();

            return dados;
        }

        public async Task<CondicaoClimatica> ObterHojeAsync()
        {
            var conexao = await AbrirConexaoAsync();
            var condicao = await conexao.QueryFirstOrDefaultAsync<CondicaoClimatica>(
                "SELECT * FROM vwCondicaoHoje");

            if (condicao == null)
                condicao = GerarPrevisaoSimulada().First();

            return condicao;
        }

        // TODO: substituir por OpenWeatherMap
        private List<CondicaoClimatica> GerarPrevisaoSimulada()
        {
            var rng = new Random();
            var hoje = DateTime.Today;
            var climas = new[] { CondicaoClima.Ensolarado, CondicaoClima.Nublado, CondicaoClima.Parcialmente_Nublado, CondicaoClima.Chuvoso };

            return Enumerable.Range(0, 7).Select(i =>
            {
                var data = hoje.AddDays(i);
                var clima = climas[rng.Next(climas.Length)];
                var faseLua = ObterFaseLua(data);

                return new CondicaoClimatica
                {
                    Id = i + 1,
                    Data = data,
                    TemperaturaMin = rng.Next(16, 22),
                    TemperaturaMax = rng.Next(26, 33),
                    Clima = clima,
                    UmidadePercent = rng.Next(55, 85),
                    VelocidadeVentoKmh = rng.Next(5, 20),
                    FaseLua = faseLua,
                    MelhorHorarioPesca = clima == CondicaoClima.Chuvoso
                        ? "Evitar — chuva prevista"
                        : "05h - 08h e 17h - 19h",
                    OrientacaoPesca = GerarOrientacao(faseLua, clima)
                };
            }).ToList();
        }

        private FaseLua ObterFaseLua(DateTime data)
        {
            // ciclo lunar ~29.5 dias, referencia: lua nova em 06/01/2000
            var dias = (data - new DateTime(2000, 1, 6)).TotalDays;
            var fase = ((dias % 29.53) + 29.53) % 29.53;

            if (fase < 7.4) return FaseLua.LuaNova;
            if (fase < 14.8) return FaseLua.QuartoCrescente;
            if (fase < 22.1) return FaseLua.LuaCheia;
            return FaseLua.QuartoMinguante;
        }

        private string GerarOrientacao(FaseLua fase, CondicaoClima clima)
        {
            var textoLua = fase switch
            {
                FaseLua.LuaCheia => "Lua cheia — peixes mais ativos à noite.",
                FaseLua.LuaNova => "Lua nova — prefira iscas de fundo.",
                FaseLua.QuartoCrescente => "Quarto crescente — atividade moderada.",
                _ => "Quarto minguante — peixes mais cautelosos."
            };

            var textoClima = clima switch
            {
                CondicaoClima.Chuvoso => " Chuva: peixes sobem às margens.",
                CondicaoClima.Ensolarado => " Sol: pesque mais fundo durante o dia.",
                CondicaoClima.Nublado => " Nublado: boa condição o dia todo.",
                CondicaoClima.Tempestade => " Tempestade: evite pescar.",
                _ => ""
            };

            return textoLua + textoClima;
        }
    }
}

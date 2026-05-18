using System;
using FisgadaCerta.Dominio.Enumeradores;

namespace FisgadaCerta.Api.Models.Resposta
{
    public class LoginResposta
    {
        public string Token { get; set; } = string.Empty;
        public string TipoToken { get; set; } = "Bearer";
        public DateTime Expiracao { get; set; }
        public UsuarioResposta Usuario { get; set; } = null!;
    }

    public class UsuarioResposta
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public TipoUsuario TipoUsuario { get; set; }
        public string TipoUsuarioDescricao => TipoUsuario.ToString();
        public NivelPescador NivelPescador { get; set; }
        public string NivelPescadorDescricao => NivelPescador.ToString();
        public bool Ativo { get; set; }
        public DateTime DataCadastro { get; set; }
    }

    public class PeixeResposta
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string NomeCientifico { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string HabitatDescricao { get; set; } = string.Empty;
        public string Isca { get; set; } = string.Empty;
        public string MelhorHorario { get; set; } = string.Empty;
        public string MelhorEstacao { get; set; } = string.Empty;
        public double PesoMedioKg { get; set; }
        public double ComprimentoMedioCm { get; set; }
    }

    public class DicaResposta
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string UrlVideo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public NivelDica Nivel { get; set; }
        public string NivelDescricao => Nivel.ToString();
        public DateTime DataPublicacao { get; set; }
    }

    public class CondicaoClimaticaResposta
    {
        public DateTime Data { get; set; }
        public string DiaSemana => Data.ToString("dddd", new System.Globalization.CultureInfo("pt-BR"));
        public double TemperaturaMin { get; set; }
        public double TemperaturaMax { get; set; }
        public CondicaoClima Clima { get; set; }
        public string ClimaDescricao => Clima.ToString().Replace("_", " ");
        public double UmidadePercent { get; set; }
        public double VelocidadeVentoKmh { get; set; }
        public FaseLua FaseLua { get; set; }
        public string FaseLuaDescricao => FaseLua.ToString().Replace("Quarto", "Quarto ");
        public string MelhorHorarioPesca { get; set; } = string.Empty;
        public string OrientacaoPesca { get; set; } = string.Empty;
    }
}

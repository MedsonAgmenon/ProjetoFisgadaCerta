using System;
using FisgadaCerta.Dominio.Enumeradores;

namespace FisgadaCerta.Dominio.Entidade
{
    public class CondicaoClimatica
    {
        public int Id { get; set; }
        public DateTime Data { get; set; }
        public double TemperaturaMin { get; set; }
        public double TemperaturaMax { get; set; }
        public CondicaoClima Clima { get; set; }
        public double UmidadePercent { get; set; }
        public double VelocidadeVentoKmh { get; set; }
        public FaseLua FaseLua { get; set; }
        public string MelhorHorarioPesca { get; set; } = string.Empty;
        public string OrientacaoPesca { get; set; } = string.Empty;
    }
}

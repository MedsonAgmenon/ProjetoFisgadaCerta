namespace FisgadaCerta.Dominio.Entidade
{
    public class PeixeNativo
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
        public bool Ativo { get; set; } = true;
    }
}

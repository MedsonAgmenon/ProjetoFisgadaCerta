using System;
using FisgadaCerta.Dominio.Enumeradores;

namespace FisgadaCerta.Dominio.Entidade
{
    public class Dica
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string UrlVideo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public NivelDica Nivel { get; set; }
        public bool Ativo { get; set; } = true;
        public DateTime DataPublicacao { get; set; } = DateTime.Now;
    }
}

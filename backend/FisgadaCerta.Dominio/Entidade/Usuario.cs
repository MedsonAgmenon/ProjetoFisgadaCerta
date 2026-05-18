using System;
using FisgadaCerta.Dominio.Enumeradores;

namespace FisgadaCerta.Dominio.Entidade
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public TipoUsuario TipoUsuario { get; set; }
        public NivelPescador NivelPescador { get; set; } = NivelPescador.Iniciante;
        public bool Ativo { get; set; } = true;
        public DateTime DataCadastro { get; set; } = DateTime.UtcNow;
    }
}

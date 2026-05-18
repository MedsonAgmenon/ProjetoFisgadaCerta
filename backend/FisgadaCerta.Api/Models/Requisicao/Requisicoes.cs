using System.ComponentModel.DataAnnotations;
using FisgadaCerta.Dominio.Enumeradores;

namespace FisgadaCerta.Api.Models.Requisicao
{
    public class LoginRequisicao
    {
        [Required(ErrorMessage = "E-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Senha é obrigatória.")]
        public string Senha { get; set; } = string.Empty;
    }

    public class UsuarioCriar
    {
        [Required(ErrorMessage = "Nome é obrigatório.")]
        [StringLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Senha é obrigatória.")]
        [MinLength(6, ErrorMessage = "Senha deve ter ao menos 6 caracteres.")]
        public string Senha { get; set; } = string.Empty;

        public NivelPescador NivelPescador { get; set; } = NivelPescador.Iniciante;
    }

    public class UsuarioAtualizar
    {
        [Required(ErrorMessage = "Nome é obrigatório.")]
        [StringLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        public string Email { get; set; } = string.Empty;

        public TipoUsuario TipoUsuario { get; set; }
        public NivelPescador NivelPescador { get; set; } = NivelPescador.Iniciante;
    }

    public class UsuarioAlterarSenha
    {
        [Required(ErrorMessage = "Senha antiga é obrigatória.")]
        public string SenhaAntiga { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nova senha é obrigatória.")]
        [MinLength(6, ErrorMessage = "Senha deve ter ao menos 6 caracteres.")]
        public string Senha { get; set; } = string.Empty;
    }

    public class PeixeCriar
    {
        [Required(ErrorMessage = "Nome do peixe é obrigatório.")]
        [StringLength(150)]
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

    public class PeixeAtualizar : PeixeCriar
    {
        public int Id { get; set; }
    }

    public class DicaCriar
    {
        [Required(ErrorMessage = "Título é obrigatório.")]
        [StringLength(200)]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Descrição é obrigatória.")]
        public string Descricao { get; set; } = string.Empty;

        public string UrlVideo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public NivelDica Nivel { get; set; }
    }

    public class DicaAtualizar : DicaCriar
    {
        public int Id { get; set; }
    }
}

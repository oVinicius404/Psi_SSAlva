using PsiSSalva.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PsiSSalva.Models
{
    public class PerfilProfissional
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UsuarioId { get; set; }
        [ForeignKey("UsuarioId")]
        public Usuario? Usuario { get; set; }

        [Required, MaxLength(30)]
        public string Categoria { get; set; } = "Psicologo";

        [Required, MaxLength(30)]
        public string RegistroProfissional { get; set; } = string.Empty;

        [Required, MaxLength(30)]
        public string TipoVinculo { get; set; } = "ConsultorioProprio";

        [MaxLength(100)]
        public string? NomeAgenciaOuClinica { get; set; }

        [Required, MaxLength(100)]
        public string Especialidade { get; set; } = string.Empty; 

        [Column(TypeName = "decimal(10,2)")]
        public decimal ValorSessao { get; set; } 

        public bool AtendimentoOnline { get; set; }
        public bool AtendimentoPresencial { get; set; }
        public bool TerapiaCasal { get; set; }

        [MaxLength(250)]
        public string? Endereco { get; set; }
        [MaxLength(100)]
        public string? Cidade { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        [MaxLength(500)]
        public string? Bio { get; set; }
    }
}
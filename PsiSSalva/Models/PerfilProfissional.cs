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

        // "Psicologo" ou "Psiquiatra"
        [Required, MaxLength(30)]
        public string Categoria { get; set; } = "Psicologo";

        // CRP ou CRM
        [Required, MaxLength(30)]
        public string RegistroProfissional { get; set; } = string.Empty;

        // "ConsultorioProprio" ou "Agencia"
        [Required, MaxLength(30)]
        public string TipoVinculo { get; set; } = "ConsultorioProprio";

        [MaxLength(100)]
        public string? NomeAgenciaOuClinica { get; set; }

        [Required, MaxLength(100)]
        public string Especialidade { get; set; } = string.Empty; // Ex: TCC, Psicanálise, Ansiedade

        [Column(TypeName = "decimal(10,2)")]
        public decimal ValorSessao { get; set; } // Destaque para valores sociais/acessíveis

        public bool AtendimentoOnline { get; set; }
        public bool AtendimentoPresencial { get; set; }
        public bool TerapiaCasal { get; set; }

        // Dados para o Mapa Interativo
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
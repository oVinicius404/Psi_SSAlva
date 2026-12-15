using PsiSSalva.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PsiSSalva.Models
{
    public class Agendamento
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ClienteId { get; set; }
        [ForeignKey("ClienteId")]
        public Usuario? Cliente { get; set; }

        [Required]
        public int ProfissionalId { get; set; }
        [ForeignKey("ProfissionalId")]
        public PerfilProfissional? Profissional { get; set; }

        [Required]
        public DateTime DataHora { get; set; }

        // "Online" ou "Presencial"
        [Required, MaxLength(20)]
        public string Modalidade { get; set; } = "Online";

        // "Individual" ou "Casal"
        [Required, MaxLength(20)]
        public string TipoSessao { get; set; } = "Individual";

        // "Pendente", "Confirmado", "Cancelado"
        [Required, MaxLength(20)]
        public string Status { get; set; } = "Pendente";

        [MaxLength(300)]
        public string? Observacoes { get; set; }
    }
}
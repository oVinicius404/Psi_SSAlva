using PsiSSalva.Models;
using System.ComponentModel.DataAnnotations;

namespace PsiSSalva.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string SenhaHash { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Telefone { get; set; } = string.Empty; // WhatsApp para contato direto

        // Perfis: "Cliente", "Profissional", "Admin"
        [Required, MaxLength(20)]
        public string Role { get; set; } = "Cliente";

        public PerfilProfissional? PerfilProfissional { get; set; }
    }
}
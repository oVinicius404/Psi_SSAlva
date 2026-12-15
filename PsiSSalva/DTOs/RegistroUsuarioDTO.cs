namespace PsiSSalva.DTOs
{
    public class RegistroUsuarioDTO
    {
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Role { get; set; } = "Cliente"; // "Cliente" ou "Profissional"
    }
}

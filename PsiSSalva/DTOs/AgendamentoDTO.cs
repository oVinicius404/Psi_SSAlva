namespace PsiSSalva.DTOs
{
    public class AgendamentoDTO
    {
        public int ProfissionalId { get; set; }
        public DateTime DataHora { get; set; }
        public string Modalidade { get; set; } = "Online";
        public string TipoSessao { get; set; } = "Individual";
        public string? Observacoes { get; set; }
    }
}

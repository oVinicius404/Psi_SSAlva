namespace PsiSSalva.DTOs
{
    public class ProfissionalDTO
    {
        public string Categoria { get; set; } = "Psicologo";
        public string RegistroProfissional { get; set; } = string.Empty;
        public string TipoVinculo { get; set; } = "ConsultorioProprio";
        public string? NomeAgenciaOuClinica { get; set; }
        public string Especialidade { get; set; } = string.Empty;
        public decimal ValorSessao { get; set; }
        public bool AtendimentoOnline { get; set; }
        public bool AtendimentoPresencial { get; set; }
        public bool TerapiaCasal { get; set; }
        public string? Endereco { get; set; }
        public string? Cidade { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Bio { get; set; }
    }
}

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PsiSSalva.Data;
using PsiSSalva.Interfaces;
using PsiSSalva.Models;
using PsiSSalva.Repository;
using PsiSSalva.Services;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IProfissionalRepository, ProfissionalRepository>();
builder.Services.AddScoped<IAgendamentoRepository, AgendamentoRepository>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProfissionalService, ProfissionalService>();
builder.Services.AddScoped<IAgendamentoService, AgendamentoService>();

var key = Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"]!);
builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "noSSAterapia API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Insira o token JWT desta forma: Bearer {seu_token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    string Hash(string s) => Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(s)));

    if (!db.Usuarios.Any(u => u.Role == "Admin"))
    {
        db.Usuarios.Add(new Usuario
        {
            Nome = "Administrador noSSA Terapia",
            Email = "admin@nossaterapia.com",
            SenhaHash = Hash("123456"),
            Telefone = "71999990000",
            Role = "Admin"
        });
        db.SaveChanges();
    }

    if (!db.PerfisProfissionais.Any())
    {
        var exemplos = new List<(Usuario u, PerfilProfissional p)>
        {
            (new Usuario { Nome = "Núcleo Itapuã Saúde", Email = "itapua@nossaterapia.com", SenhaHash = Hash("123456"), Telefone = "71988112233", Role = "Profissional" },
             new PerfilProfissional { Categoria = "Psicologo", RegistroProfissional = "CRP 03/27765", TipoVinculo = "Agencia", NomeAgenciaOuClinica = "Núcleo Itapuã Saúde", Especialidade = "TCC, Ansiedade e Casal", ValorSessao = 40, AtendimentoOnline = true, AtendimentoPresencial = true, TerapiaCasal = true, Endereco = "Av. Dorival Caymmi, 1420 - Itapuã", Cidade = "Salvador - Itapuã", Latitude = -12.9482, Longitude = -38.3614, Bio = "Valores populares e terapia de casal com acolhimento humanizado em Itapuã." }),

            (new Usuario { Nome = "Clínica Mente Leve", Email = "liberdade@nossaterapia.com", SenhaHash = Hash("123456"), Telefone = "71988223344", Role = "Profissional" },
             new PerfilProfissional { Categoria = "Psicologo", RegistroProfissional = "CRP 03/22110", TipoVinculo = "Agencia", NomeAgenciaOuClinica = "Clínica Mente Leve", Especialidade = "Psicanálise e Luto", ValorSessao = 45, AtendimentoOnline = false, AtendimentoPresencial = true, TerapiaCasal = false, Endereco = "Estrada da Liberdade, 412 - Liberdade", Cidade = "Salvador - Liberdade", Latitude = -12.9456, Longitude = -38.4975, Bio = "Clínica-escola com atendimento supervisionado a preço social." }),

            (new Usuario { Nome = "Dra. Amanda Guene", Email = "amanda@nossaterapia.com", SenhaHash = Hash("123456"), Telefone = "71991513315", Role = "Profissional" },
             new PerfilProfissional { Categoria = "Psicologo", RegistroProfissional = "CRP 03/16689", TipoVinculo = "ConsultorioProprio", NomeAgenciaOuClinica = "Espaço Amanda Guene", Especialidade = "TCC, Jovens Adultos e Carreira", ValorSessao = 50, AtendimentoOnline = true, AtendimentoPresencial = true, TerapiaCasal = true, Endereco = "Rua Silveira Martins, 890 - Cabula", Cidade = "Salvador - Cabula", Latitude = -12.9560, Longitude = -38.4590, Bio = "Atendimento acessível para estudantes, jovens adultos e terapia de casal." }),

            (new Usuario { Nome = "Dr. Rafael Mendes", Email = "rafael@nossaterapia.com", SenhaHash = Hash("123456"), Telefone = "71988445566", Role = "Profissional" },
             new PerfilProfissional { Categoria = "Psicologo", RegistroProfissional = "CRP 03/19842", TipoVinculo = "ConsultorioProprio", NomeAgenciaOuClinica = "Consultório Pituba", Especialidade = "Terapia de Casal e Vínculos", ValorSessao = 60, AtendimentoOnline = true, AtendimentoPresencial = true, TerapiaCasal = true, Endereco = "Av. Paulo VI, 1100 - Pituba", Cidade = "Salvador - Pituba", Latitude = -12.9998, Longitude = -38.4572, Bio = "Escuta ativa para conflitos conjugais, autoestima e regulação emocional." }),

            (new Usuario { Nome = "Dra. Camila Vasconcelos", Email = "camila@nossaterapia.com", SenhaHash = Hash("123456"), Telefone = "71988556677", Role = "Profissional" },
             new PerfilProfissional { Categoria = "Psicologo", RegistroProfissional = "CRP 03/31094", TipoVinculo = "ConsultorioProprio", NomeAgenciaOuClinica = "Consultório Farol da Barra", Especialidade = "Terapia Humanista e LGBTQIA+", ValorSessao = 80, AtendimentoOnline = true, AtendimentoPresencial = true, TerapiaCasal = true, Endereco = "Av. Oceânica, 540 - Barra", Cidade = "Salvador - Barra", Latitude = -13.0086, Longitude = -38.5295, Bio = "Ambiente seguro e afirmativo perto do Farol da Barra ou via teleatendimento." }),

            (new Usuario { Nome = "Dr. Bruno Azevedo", Email = "bruno@nossaterapia.com", SenhaHash = Hash("123456"), Telefone = "71988667788", Role = "Profissional" },
             new PerfilProfissional { Categoria = "Psiquiatra", RegistroProfissional = "CRM-BA 28410", TipoVinculo = "ConsultorioProprio", NomeAgenciaOuClinica = "Instituto Rio Vermelho", Especialidade = "Psiquiatria, TDAH e Depressão", ValorSessao = 150, AtendimentoOnline = true, AtendimentoPresencial = true, TerapiaCasal = false, Endereco = "Rua da Paciência, 210 - Rio Vermelho", Cidade = "Salvador - Rio Vermelho", Latitude = -13.0124, Longitude = -38.4910, Bio = "Psiquiatria baseada em evidências com acompanhamento humanizado e acessível." }),

            (new Usuario { Nome = "Dra. Helena Castro", Email = "helena@nossaterapia.com", SenhaHash = Hash("123456"), Telefone = "71993451234", Role = "Profissional" },
             new PerfilProfissional { Categoria = "Psicologo", RegistroProfissional = "CRP 03/24567", TipoVinculo = "ConsultorioProprio", NomeAgenciaOuClinica = "Espaço Acolher Graça", Especialidade = "Terapia Infantil, Família e Ansiedade", ValorSessao = 65, AtendimentoOnline = true, AtendimentoPresencial = true, TerapiaCasal = false, Endereco = "Av. Princesa Leopoldina, 145 - Graça", Cidade = "Salvador - Graça", Latitude = -12.9962, Longitude = -38.5245, Bio = "Acompanhamento psicológico focado no desenvolvimento emocional de crianças, adolescentes e orientação parental." }),

            (new Usuario { Nome = "Clínica Caminhos da Mente", Email = "caminhos@nossaterapia.com", SenhaHash = Hash("123456"), Telefone = "71994567890", Role = "Profissional" },
             new PerfilProfissional { Categoria = "Psicologo", RegistroProfissional = "CRP 03/33412", TipoVinculo = "Agencia", NomeAgenciaOuClinica = "Clínica Caminhos da Mente", Especialidade = "Burnout, Autoestima e Relacionamentos", ValorSessao = 55, AtendimentoOnline = true, AtendimentoPresencial = true, TerapiaCasal = true, Endereco = "Rua Ewerton Visco, 290 - Caminho das Árvores", Cidade = "Salvador - Caminho das Árvores", Latitude = -12.9815, Longitude = -38.4582, Bio = "Equipe multidisciplinar oferecendo psicoterapia com valor social para adultos e casais em Salvador." }),

            (new Usuario { Nome = "Dr. Lucas Barreto", Email = "lucas@nossaterapia.com", SenhaHash = Hash("123456"), Telefone = "71995678901", Role = "Profissional" },
             new PerfilProfissional { Categoria = "Psiquiatra", RegistroProfissional = "CRM-BA 31580", TipoVinculo = "ConsultorioProprio", NomeAgenciaOuClinica = "Consultório Ondina Saúde", Especialidade = "Psiquiatria, Insônia e Transtornos de Humor", ValorSessao = 130, AtendimentoOnline = true, AtendimentoPresencial = false, TerapiaCasal = false, Endereco = "Av. Oceânica, 2400 - Ondina", Cidade = "Salvador - Ondina", Latitude = -13.0086, Longitude = -38.5105, Bio = "Atendimento psiquiátrico online com foco em diagnóstico cuidadoso, manejo medicamentoso e qualidade do sono." })
        };

        foreach (var item in exemplos)
        {
            db.Usuarios.Add(item.u);
            db.SaveChanges();
            item.p.UsuarioId = item.u.Id;
            db.PerfisProfissionais.Add(item.p);
            db.SaveChanges();
        }
    }
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
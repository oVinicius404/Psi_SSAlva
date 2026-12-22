Título do Repositório: Psi_SSAlva

1. Descrição do Projeto
O noSSA TERAPIA é uma plataforma web full-stack desenvolvida em ASP.NET Core projetada para conectar pessoas em Salvador (BA) a psicólogos, psiquiatras e clínicas que oferecem atendimento com valores sociais, seja presencial ou online. O sistema permite a busca de profissionais com filtros avançados e mapa interativo, o gerenciamento de anúncios de consultórios, o agendamento de sessões e o controle de acesso baseado em perfis de usuário (Cliente, Profissional e Administrador).

2. Tecnologias Utilizadas
Linguagem: C#, JavaScript, HTML5 e CSS3

Framework: ASP.NET Core (.NET)

Banco de Dados: MySQL (com Entity Framework Core)

Front-end e Mapas: Interface responsiva (SPA) com tema claro/escuro, Bootstrap Icons e Leaflet.js (OpenStreetMap)

Segurança: Autenticação via token JWT com controle de permissões por perfil (Roles)

Documentação de API: Swagger

3. Instruções de Execução
Para rodar o projeto localmente, siga os passos abaixo:

Clone o repositório utilizando o comando:
git clone: https://github.com/oVinicius404/Psi_SSAlva.git

Navegue até a pasta do projeto:
cd Psi_SSAlva

Configure a Connection String do seu banco de dados MySQL local no arquivo appsettings.json.

Abra o terminal e execute as migrations para criar as tabelas no banco de dados (ou deixe o db.Database.Migrate() executar automaticamente na inicialização):
dotnet ef database update

Inicie a aplicação com o comando (ou aperte F5 no Visual Studio):
dotnet run

Acesse a aplicação no navegador (ex.: https://localhost:7203 ou http://localhost:5108) e a interface do Swagger em /swagger.

4. Endpoints da API
Abaixo estão os principais endpoints disponíveis no sistema:

POST /api/auth/login: Recebe as credenciais do usuário, realiza a autenticação e retorna o token JWT.

POST /api/auth/register: Cadastra um novo usuário na plataforma (Cliente ou Profissional).

GET /api/profissionais: Retorna a lista de profissionais e consultórios ativos no catálogo.

POST /api/profissionais / PUT /api/profissionais: Permite que o profissional cadastre ou atualize o anúncio do seu consultório ou clínica.

POST /api/agendamentos: Permite que um cliente solicite um novo agendamento com um profissional.

GET /api/agendamentos/meus: Retorna os agendamentos vinculados ao usuário autenticado (seja como cliente ou como profissional).

PATCH /api/agendamentos/{id}/status: Atualiza o status de um agendamento existente (Confirmado ou Recusado).

5. Instalações NuGet
Swagger:
Swashbuckle.AspNetCore
- Versão 7.0.0

Entity:
Pomelo.EntityFrameworkCore.MySql
Microsoft.EntityFrameworkCore.Tools
Microsoft.EntityFrameworkCore.Design
- Versão 9.0.0

Auth:
Microsoft.AspNetCore.Authentication.JwtBearer
- Versão 10.0.0

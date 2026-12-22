# agpsi_backend — API de gestão de atendimentos psicológicos

## 1. Descrição do Projeto

API REST desenvolvida por Igor Andrade Soares para o projeto final do curso de Programação Back-End do Ford Enter. Atende à página pública e ao painel do consultório de Amanda Guene. A API autentica usuários, recebe avaliações, mantém o cadastro de pacientes e relaciona os agendamentos às fichas de evolução.

Um paciente pode ser cadastrado antes da primeira consulta. Cada agendamento pertence a um único paciente e admite, no máximo, uma ficha. Ao salvar a ficha, a API marca o agendamento como `realizado` na mesma transação. Uma ficha existente permite corrigir o texto e impede remover ou remarcar o atendimento.

O Google Agenda é opcional. Quando configurado, recebe um evento privado de 50 minutos chamado **Atendimento**. A aplicação mantém o início no PostgreSQL e não envia nomes, contatos ou anotações clínicas ao Google.

## 2. Tecnologias Utilizadas

| Finalidade | Tecnologia |
| --- | --- |
| Linguagem e framework | C# e ASP.NET Core Web API sobre .NET 10 |
| Persistência | Entity Framework Core 9, migrations e provedor Npgsql 9.0.1 |
| Banco de dados | PostgreSQL local ou hospedado no Supabase |
| Autenticação | JWT Bearer e PasswordHasher do ASP.NET Core Identity |
| Documentação e testes manuais | OpenAPI e Swagger UI com Swashbuckle 7 |
| Calendário | Google Calendar API v3, Google.Apis.Auth 1.80 e HttpClient |
| Publicação | Docker e Render |

Os controllers recebem as requisições, os serviços aplicam as regras de negócio e os repositórios consultam o banco pelo `AppDbContext`. Os DTOs separam os campos recebidos e devolvidos pela API das entidades persistidas.

## 3. Instruções de Execução

### 3.1 Preparar o ambiente

Para rodar localmente, instale Git, o SDK .NET 10 e PostgreSQL. Crie um banco de desenvolvimento vazio, por exemplo `agpsi_local`, com um usuário autorizado a criar tabelas. Use apenas dados fictícios.

```bash
git clone https://github.com/igors89/agpsi_backend.git
cd agpsi_backend
dotnet restore
```

Para aplicar as migrations, confira a versão da ferramenta com `dotnet ef --version`. Caso ainda não esteja instalada, use a versão correspondente ao EF Core do projeto.

```bash
dotnet tool install --global dotnet-ef --version 9.0.0 --allow-roll-forward
```

### 3.2 Definir a conexão e o JWT

O projeto já possui um `UserSecretsId`. Execute os comandos abaixo na pasta do projeto ou crie os campos abaixo no formato JSON no arquivo appsettings.json, se não quiser gerar um user-secrets.

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=agpsi_local;Uid=<usuario>;Password=<senha>"
dotnet user-secrets set "Jwt:Key" "<chave-aleatoria>"
dotnet user-secrets set "Jwt:Issuer" "minhaapi"
dotnet user-secrets set "Jwt:Audience" "LibUser"
```

```json
"ConnectionStrings": {
    "DefaultConn": "host=localhost;port=5432;database=agpsi_local;user=<usuario>;password=<senha>;"
  },
  "Jwt":{
    "Key": "[CHAVE_SECRETA_AQUI]",
    "Issuer": "apiAulaSenai",
    "Audience": "LibUser"
  }
```

### 3.3 Aplicar as migrations e iniciar a API

Confirme que a conexão aponta para o banco de desenvolvimento. O primeiro comando aplica as migrations existentes. O segundo inicia o perfil HTTP definido em `Properties/launchSettings.json`.

```bash
dotnet ef database update -- --environment Development
dotnet run --launch-profile http
```

Abra [http://localhost:5006/swagger](http://localhost:5006/swagger). O contrato OpenAPI está disponível em [swagger/v1/swagger.json](http://localhost:5006/swagger/v1/swagger.json). O perfil `https` também disponibiliza a porta 7224.

### 3.4 Testar o primeiro atendimento pelo Swagger

1. Envie `POST /api/Auth/registrar` com `nome`, `senha` e, se desejar, `email`. Use um nome ainda não cadastrado.
2. Use o mesmo nome e senha em `POST /api/Auth/login`. Copie o campo `token`.
3. Clique em **Authorize** no Swagger e cole apenas o token no campo Bearer. Em clientes HTTP, envie o cabeçalho `Authorization: Bearer <token>`. O JWT tem validade nominal de duas horas.
4. Envie o cadastro abaixo em `POST /api/Paciente` e consulte `GET /api/Paciente` para identificar o `id` criado. O frontend representa `dataInicio` em milissegundos desde a época Unix.

```json
{
  "nome": "Marina Dias",
  "contato": 71900000001,
  "dataInicio": 1768186800000
}
```

5. Em `POST /api/Agendamento`, substitua `pacienteId` pelo identificador obtido. Para testar uma ficha imediatamente, escolha uma data e hora já iniciadas na Bahia.

```json
{
  "pacienteId": 1,
  "dataHora": "2026-04-15T09:30:00",
  "status": "agendado"
}
```

6. Use o `id` da resposta anterior em `POST /api/Sessao`. O campo `agendamentoId` identifica o atendimento. O paciente é determinado por esse vínculo.

```json
{
  "agendamentoId": 1,
  "registro": "Exemplo fictício de evolução do atendimento."
}
```

7. Consulte `GET /api/Sessao/paciente/{pacienteId}` e `GET /api/Agendamento/{id}`. Confira o histórico e o status `realizado`. Uma segunda ficha para o mesmo agendamento retorna HTTP 409.

### 3.5 Integrar com o frontend e o Google Agenda

A política CORS em `Program.cs` permite a origem `https://ford-enter-sprint-final.vercel.app`. Para desenvolver em `localhost:4200`, use o proxy descrito na seção 3 do README do [frontend](https://github.com/igors89/Ford_Enter_Sprint_Final).

A sincronização com o Google Agenda é opcional e segue do sistema para o Google.

O serviço persiste o identificador do evento antes do envio. Se a sincronização falhar, o agendamento permanece no banco com `sincronizado` igual a `false` e a operação pode ser repetida. Cancelar preserva o agendamento local e remove o evento remoto. Uma exclusão definitiva com evento vinculado depende da confirmação da remoção no Google.

## 4. Endpoints da API

A tabela relaciona as 21 operações do contrato. A coluna **JWT** representa a exigência aplicada pelos controllers.

| Método | Caminho | JWT | Operação |
| --- | --- | --- | --- |
| POST | `/api/Auth/registrar` | Não | Cadastrar um usuário com nome único. |
| POST | `/api/Auth/login` | Não | Validar as credenciais e retornar `token` e `usuario`. |
| GET | `/api/Avaliacao` | Não | Listar avaliações na propriedade `reviews`. |
| POST | `/api/Avaliacao` | Não | Receber nome, nota de 1 a 5 e relato. |
| PUT | `/api/Avaliacao/{id}` | Sim | Atualizar uma avaliação. |
| DELETE | `/api/Avaliacao/{id}` | Sim | Excluir uma avaliação. |
| GET | `/api/Paciente` | Não | Listar pacientes sem carregar o histórico de sessões. |
| POST | `/api/Paciente` | Não | Cadastrar nome, contato e início do tratamento. |
| PUT | `/api/Paciente/{id}` | Sim | Atualizar os dados do paciente. |
| DELETE | `/api/Paciente/{id}` | Sim | Excluir o paciente somente se não houver nenhum agendamento vinculado. |
| GET | `/api/Agendamento` | Sim | Listar horários e aceitar os filtros opcionais `pacienteId` e `mes`. |
| GET | `/api/Agendamento/{id}` | Sim | Consultar um agendamento. |
| GET | `/api/Agendamento/pendentes/{pacienteId}` | Sim | Listar atendimentos iniciados, sem ficha e sem cancelamento. |
| POST | `/api/Agendamento` | Sim | Agendar um atendimento para um paciente existente. |
| PUT | `/api/Agendamento/{id}` | Sim | Alterar o paciente, o horário ou o status antes da ficha. |
| DELETE | `/api/Agendamento/{id}` | Sim | Excluir um agendamento sem ficha. |
| POST | `/api/Agendamento/{id}/sincronizar` | Sim | Tentar de novo o envio pendente ao Google Agenda. |
| GET | `/api/Sessao/paciente/{pacienteId}` | Sim | Consultar o histórico em ordem decrescente de atendimento. |
| GET | `/api/Sessao/{id}` | Sim | Obter a ficha pelo identificador da sessão. |
| POST | `/api/Sessao` | Sim | Registrar a evolução e marcar o atendimento como realizado. |
| PUT | `/api/Sessao/{id}` | Sim | Alterar o texto sem transferir a sessão para outro agendamento. |

**Datas e filtros.** A consulta `GET /api/Agendamento?pacienteId=1&mes=2026-04-01` seleciona o mês de abril no fuso da Bahia. A API interpreta horários sem fuso como `America/Bahia`, respeita o deslocamento informado, grava em UTC e devolve o horário do consultório.

**Validações.** O paciente tem nome de até 20 caracteres e contato numérico de 11 dígitos. Os status aceitos são `agendado`, `realizado` e `cancelado`. A ficha exige texto de até 2.500 caracteres e um atendimento que já começou, não foi cancelado e ainda não possui ficha. Não existe rota para excluir sessões.

**Acesso.** O cadastro de usuários e as operações GET e POST de pacientes e avaliações estão públicos nesta versão. Os dados são compartilhados entre as contas do sistema. Antes de utilizar dados clínicos reais, restrinja o cadastro de usuários e o acesso aos pacientes no servidor.

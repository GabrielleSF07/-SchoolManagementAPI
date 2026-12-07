# API Escolar

API REST em ASP.NET Core (.NET 10) para cadastrar e consultar cursos, turmas, usuários, matrículas e notas. Os dados são armazenados no PostgreSQL com Entity Framework Core.

## Como funciona

Quando chega uma requisição como `GET /api/cursos/1`, o controller recebe o ID e chama o serviço. O serviço usa o repositório para consultar o PostgreSQL e devolve os dados ao controller. Se o curso existir, a API responde com `200 OK` e o curso em JSON. Se o curso não existir, responde com `404 Not Found`. O middleware trata exceções inesperadas e devolve `500 Internal Server Error`.

| Projeto | Responsabilidade |
| --- | --- |
| `Escola.API` | Recebe requisições HTTP e monta as respostas. |
| `Escola.Aplicattion` | Implementa as operações dos serviços e define os DTOs de entrada e saída. |
| `Escola.Domain` | Define as entidades e as interfaces dos repositórios. |
| `Escola.Infra.Data` | Acessa o PostgreSQL e mantém as migrations. |
| `Escola.Infra.Ioc` | Registra os serviços, os repositórios e a conexão com o banco. |

## Rotas

Os recursos estão disponíveis em `/api/cursos`, `/api/turmas`, `/api/usuarios`, `/api/matriculas` e `/api/notas`. Use `GET` na rota base para listar e `POST` para cadastrar. Acrescente `/{id}` para consultar (`GET`), atualizar (`PUT`) ou excluir (`DELETE`) um registro.

## Como rodar e testar

1. Tenha o SDK do .NET 10 e um PostgreSQL em execução. Configure `ConnectionStrings:DefaultConnection` para apontar para o seu banco e aplique as migrations do projeto `Escola.Infra.Data`.
2. Na raiz do repositório, execute `dotnet run --project Escola.API --launch-profile http`.
3. Em outro terminal, execute `curl.exe -i http://localhost:5089/api/cursos` para listar os cursos. O documento OpenAPI está disponível em `http://localhost:5089/openapi/v1.json` no ambiente de desenvolvimento.

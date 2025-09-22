# DatumBlog

API monolítica em **.NET 8** com **Entity Framework Core (SQL Server)**, **JWT** e **WebSockets** para notificar novos posts em tempo real.

- **Arquitetura em camadas**: `Domain` → `Application` → `Data` → `API`
- **Requisitos do desafio**: autenticação (registro/login), CRUD de postagens, visualização pública, notificação em tempo real por WebSockets.

---

## Índice
- [Pré‑requisitos](#pré-requisitos)
- [Como obter o código](#como-obter-o-código)
- [Estrutura do projeto](#estrutura-do-projeto)
- [Configuração (appsettings)](#configuração-appsettings)
- [Instalação e execução](#instalação-e-execução)
- [Migrações (EF Core)](#migrações-ef-core)
- [Testes rápidos](#testes-rápidos)
  - [Swagger](#swagger)
  - [Postman (collection)](#postman-collection)
  - [cURL / PowerShell](#curl--powershell)
- [WebSocket (tempo real)](#websocket-tempo-real)
- [Design e SOLID](#design-e-solid)
- [Solução de problemas](#solução-de-problemas)
- [Licença](#licença)

---

## Pré-requisitos
- **.NET SDK 8.x**
- **SQL Server** (ex.: SQL Express / LocalDB)
- (Opcional) **Postman** para testes
- (Opcional) **Node.js** para testar WebSocket com `wscat`

> **SQLite** também pode ser usado (ver notas em [Solução de problemas](#solução-de-problemas)).

---

## Como obter o código
Clone o repositório:

```bash
git clone https://github.com/bassoonegri/DatumBlog.git
cd DatumBlog
```

---

## Estrutura do projeto
```
src/
  DatumBlog/                    # API (ASP.NET Core)
    Controllers/
      AuthController.cs
      PostsController.cs
    Realtime/
      WebSocketHub.cs
      WebSocketNotificationBus.cs
    Program.cs
    appsettings.json

  DatumBlog.Application/        # Camada de aplicação
    Dtos/
      AuthDtos.cs
      PostDtos.cs
    Services/
      IAuthService.cs
      AuthService.cs
      IPostService.cs
      PostService.cs
      INotificationBus.cs

  DatumBlog.Data/               # Infra (EF Core)
    Ef/
      BlogDb.cs
      BlogDbFactory.cs
    Repositories/
      UserRepository.cs
      PostRepository.cs

  DatumBlog.Domain/             # Domínio
    Entities/
      User.cs
      Post.cs
    Abstractions/
      IUserRepository.cs
      IPostRepository.cs
    Common/
      Result.cs
```

---

## Configuração (appsettings)
Arquivo: `src/DatumBlog/appsettings.json`

```json
{
  "ConnectionStrings": {
    "Default": "string_de_conexo"
  },
  "Jwt": {
    "Key": "troque-esta-chave-secreta-com-32-caracteres-no-minimo----"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```
---

## Instalação e execução
Na raiz do repositório:

```bash
# restaurar pacotes
dotnet restore

# (opcional) alinhar a CLI do EF Core com EF8
dotnet tool update -g dotnet-ef --version 8.0.20

# aplicar migrações e criar o banco
dotnet ef database update \
  -p src/DatumBlog.Data/DatumBlog.Data.csproj \
  -s src/DatumBlog/DatumBlog.csproj

# subir a API (porta fixa opcional)
dotnet run --project src/DatumBlog/DatumBlog.csproj --urls http://localhost:5057
```

Abra: `http://localhost:5057/swagger`

---

## Migrações (EF Core)

Gerar a primeira migration:
```bash
dotnet ef migrations add Initial \
  -p src/DatumBlog.Data/DatumBlog.Data.csproj \
  -s src/DatumBlog/DatumBlog.csproj
```

Aplicar no banco:
```bash
dotnet ef database update \
  -p src/DatumBlog.Data/DatumBlog.Data.csproj \
  -s src/DatumBlog/DatumBlog.csproj
```

**Via Package Manager Console (Visual Studio):**
1. **Startup Project**: `DatumBlog`  
2. **Default Project** (dropdown do PMC): `DatumBlog.Data`  
3. Comandos: `Add-Migration Initial` e `Update-Database`

---

## Testes rápidos

### Swagger
1. `POST /auth/register` → `{ userName, password }`  
2. `POST /auth/login` → retorna `{ token }`  
3. Clique em **Authorize** e informe `Bearer <token>`  
4. `POST /posts` (autenticado) – **use PascalCase**:  
   ```json
   { "Title": "Primeiro post", "Content": "olá mundo!" }
   ```
5. `GET /posts` (público), `GET /posts/{id}` (público)  
6. `PUT /posts/{id}` (somente autor)  
   ```json
   { "Title": "Ajustado", "Content": "texto novo" }
   ```
7. `DELETE /posts/{id}` (somente autor)

### Postman (collection)
- Importar a coleção `postman/DatumBlog.postman_collection.json` (veja abaixo um exemplo pronto)
- Variáveis usadas: `{{baseUrl}}` (default `http://localhost:5057`), `{{token}}`, `{{lastPostId}}`

### cURL / PowerShell

**PowerShell**
```powershell
$BASE = "http://localhost:5057"
$JSON = @{ "Content-Type" = "application/json" }

# register
irm "$BASE/auth/register" -Method Post -Headers $JSON -Body (@{userName="alice";password="123456"} | ConvertTo-Json)

# login
$token = (irm "$BASE/auth/login" -Method Post -Headers $JSON -Body (@{userName="alice";password="123456"} | ConvertTo-Json)).token
$auth = @{ Authorization = "Bearer $token"; "Content-Type"="application/json" }

# create
$post = irm "$BASE/posts" -Method Post -Headers $auth -Body (@{ Title="Primeiro post"; Content="olá mundo!" } | ConvertTo-Json)
$postId = $post.id

# get
irm "$BASE/posts/$postId"

# update
irm "$BASE/posts/$postId" -Method Put -Headers $auth -Body (@{ Title="Ajustado"; Content="texto novo" } | ConvertTo-Json)

# delete
irm "$BASE/posts/$postId" -Method Delete -Headers $auth
```

**bash**
```bash
BASE=http://localhost:5057
curl -s $BASE/auth/register -H 'Content-Type: application/json' -d '{"userName":"alice","password":"123456"}'
TOKEN=$(curl -s $BASE/auth/login -H 'Content-Type: application/json' -d '{"userName":"alice","password":"123456"}' | jq -r .token)

curl -s $BASE/posts -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' -d '{"Title":"Primeiro post","Content":"olá mundo!"}'
```

---

## WebSocket (tempo real)
- Endpoint: `ws://localhost:5057/ws/notifications`  
- Disparo: **apenas** quando um novo post é criado (`POST /posts`).

**Postman (WebSocket Request):**
- New → **WebSocket Request** → URL `ws://localhost:5057/ws/notifications` → **Connect**.  
- Crie um post e observe a mensagem chegando no painel do WS.

**wscat**
```bash
npx wscat -c ws://localhost:5057/ws/notifications
```

---

## Testes unitários

Os testes foram implementados com **xUnit** e **FluentAssertions**, isolando a camada de aplicação com **repositórios em memória** e um **notification bus fake** (sem EF/SQL).  
Cobertura principal: `AuthService` (registro/login/JWT) e `PostService` (criar/editar/excluir + regras de autor).

**Executar:**
```bash
dotnet test
```

---

## Design e SOLID
- **SRP**: classes com responsabilidade única (repositórios, serviços, hub WS, DTOs).
- **DIP**: controllers → `I*Service`; services → `I*Repository` e `INotificationBus` (API injeta adaptação WebSocket).
- **Camadas**: domínio puro, aplicação orquestra, infra (EF) persiste, API expõe.
- **Testabilidade**: services testáveis com *fakes* de repositório/notification.

---

## Solução de problemas
- **400 em `POST /posts`** → use `Title`/`Content` (PascalCase).  
- **401** → faltou `Authorization: Bearer <token>`.  
- **403** → usuário autenticado não é autor do post (esperado em update/delete).  
- **EF Tools/Design mismatch** → alinhe versões **8.0.20**:
  ```bash
  dotnet tool update -g dotnet-ef --version 8.0.20
  dotnet add src/DatumBlog.Data/DatumBlog.Data.csproj package Microsoft.EntityFrameworkCore --version 8.0.20
  dotnet add src/DatumBlog.Data/DatumBlog.Data.csproj package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.20
  dotnet add src/DatumBlog.Data/DatumBlog.Data.csproj package Microsoft.EntityFrameworkCore.Design --version 8.0.20
  dotnet add src/DatumBlog/DatumBlog.csproj      package Microsoft.EntityFrameworkCore.Design --version 8.0.20
  ```
- **PowerShell: quebras de linha** → use backtick `` ` `` para quebrar comandos, não `\`.
- **Trocar para SQLite**: instale `Microsoft.EntityFrameworkCore.Sqlite`, troque `UseSqlServer` por `UseSqlite` no `Program.cs` e `BlogDbFactory`, e ajuste a connection string (`Data Source=blog.db`).

---
 

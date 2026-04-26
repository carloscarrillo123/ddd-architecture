# CleanArch Demo

Aplicación de demostración que implementa **Clean Architecture** y principios de **Domain-Driven Design (DDD)** con un backend en .NET 9 y un frontend en React + TypeScript. Consume la API pública [JSONPlaceholder](https://jsonplaceholder.typicode.com/) para simular datos reales de usuarios y posts.

---

## Tabla de contenidos

- [Arquitectura](#arquitectura)
- [Stack tecnológico](#stack-tecnológico)
- [Estructura del proyecto](#estructura-del-proyecto)
- [Endpoints de la API](#endpoints-de-la-api)
- [Cómo ejecutar el proyecto](#cómo-ejecutar-el-proyecto)
- [Documentación interactiva](#documentación-interactiva)

---

## Arquitectura

El proyecto sigue el patrón de **Clean Architecture** con cuatro capas claramente separadas, donde las dependencias apuntan siempre hacia adentro:

```
┌─────────────────────────────────────┐
│           WebAPI (Presentación)     │  ← Controllers, Swagger
├─────────────────────────────────────┤
│          Application (Casos de uso) │  ← Services, DTOs, Interfaces
├─────────────────────────────────────┤
│       Infrastructure (Adaptadores)  │  ← Repositorios HTTP (JSONPlaceholder)
├─────────────────────────────────────┤
│           Domain (Núcleo)           │  ← Entidades, Value Objects, contratos
└─────────────────────────────────────┘
```

| Capa | Proyecto | Responsabilidad |
|------|----------|-----------------|
| Domain | `CleanArch.Domain` | Entidades (`User`, `Post`), interfaces de repositorio, reglas de negocio |
| Application | `CleanArch.Application` | Servicios de aplicación, DTOs, orquestación de casos de uso |
| Infrastructure | `CleanArch.Infrastructure` | Implementaciones HTTP de repositorios, modelos externos |
| Presentation | `CleanArch.WebAPI` | Controllers REST, configuración de Swagger y CORS |

---

## Stack tecnológico

**Backend**
- .NET 9 / ASP.NET Core Web API
- Swashbuckle (Swagger / OpenAPI)
- `IHttpClientFactory` para llamadas HTTP

**Frontend**
- React 19 + TypeScript
- Vite (bundler y servidor de desarrollo)
- ESLint con soporte TypeScript

**API externa**
- [JSONPlaceholder](https://jsonplaceholder.typicode.com/) — mock REST API

---

## Estructura del proyecto

```
clean_architecture/
├── CleanArch.sln
├── src/
│   ├── Domain/
│   │   ├── Entities/          # User.cs, Post.cs
│   │   ├── Interfaces/        # IPostRepository, IUserRepository
│   │   └── ValueObjects/
│   ├── Application/
│   │   ├── DTOs/              # PostDto, UserDto, CreatePostDto
│   │   ├── Interfaces/        # IPostService, IUserService
│   │   └── Services/          # PostService, UserService
│   ├── Infrastructure/
│   │   ├── ExternalServices/  # Modelos de JSONPlaceholder
│   │   └── Repositories/      # JsonPlaceholderPostRepository, JsonPlaceholderUserRepository
│   └── WebAPI/
│       ├── Controllers/       # PostsController, UsersController
│       └── Program.cs
└── frontend/
    └── src/
        ├── components/        # PostList.tsx, UserList.tsx
        ├── hooks/             # useApi.ts
        └── types/             # Interfaces TypeScript
```

---

## Endpoints de la API

### Posts

| Método | Ruta | Descripción |
|--------|------|-------------|
| `GET` | `/api/posts` | Obtener todos los posts |
| `GET` | `/api/posts/{id}` | Obtener un post por ID |
| `GET` | `/api/posts/user/{userId}` | Obtener posts de un usuario |
| `POST` | `/api/posts` | Crear un nuevo post |

**Body para crear post:**
```json
{
  "userId": 1,
  "title": "Título del post",
  "body": "Contenido del post"
}
```

### Users

| Método | Ruta | Descripción |
|--------|------|-------------|
| `GET` | `/api/users` | Obtener todos los usuarios |
| `GET` | `/api/users/{id}` | Obtener un usuario por ID |

---

## Cómo ejecutar el proyecto

### Requisitos previos

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (v18+) y npm

### Backend

```bash
# Desde la raíz del proyecto
dotnet build
dotnet run --project src/WebAPI/CleanArch.WebAPI.csproj
```

La API quedará disponible en `http://localhost:5000`.

### Frontend

```bash
cd frontend
npm install
npm run dev
```

El cliente quedará disponible en `http://localhost:5173`.

---

## Documentación interactiva

Con el backend en ejecución, accede a la documentación Swagger en:

```
http://localhost:5000/swagger
```

# PokemonBack

API REST para consultar Pokémon y armar equipos. Los datos se importan desde [PokeAPI](https://pokeapi.co) y se guardan en MySQL.

> Proyecto en desarrollo: la lógica de batalla todavía no está implementada.

## Tecnologías

- .NET 9 y ASP.NET Core
- Entity Framework Core con MySQL (Pomelo)
- ASP.NET Core Identity y JWT
- MediatR (CQRS) y FluentValidation
- Refit, como cliente de PokeAPI
- Swagger

## Estructura

| Proyecto | Responsabilidad |
|---|---|
| `PokemonBattleAPI` | Controladores, configuración y arranque |
| `Application` | Comandos, consultas, validaciones y cliente de PokeAPI |
| `Domain` | Entidades: especies, movimientos, tipos, equipos y usuarios |
| `Infrastructure` | EF Core, repositorios, migraciones, Identity y tokens |
| `Common` | Clases base, paginación y `Result<T>` |

## Puesta en marcha

Necesitas el SDK de .NET 9 o posterior, el runtime de ASP.NET Core 9, MySQL y la herramienta de EF Core (`dotnet tool install --global dotnet-ef`).

### 1. Configuración

Los valores están en `PokemonBattleAPI/appsettings.json`. Las variables de entorno tienen prioridad, y son la forma recomendada de indicar datos privados. En PowerShell:

```powershell
$env:ConnectionStrings__MySqlConnection = "server=localhost;port=3306;database=pokemon;uid=USUARIO;password=CONTRASEÑA"
$env:JwtConfig__TokenSecretKey = "UNA_CLAVE_ALEATORIA_DE_AL_MENOS_32_CARACTERES"
```

| Clave | Uso |
|---|---|
| `ConnectionStrings:MySqlConnection` | Conexión a MySQL |
| `JwtConfig:TokenSecretKey` | Clave para firmar los tokens |
| `JwtConfig:TokenExpires` | Duración del token de acceso, en horas |
| `JwtConfig:RefreshTokenExpires` | Duración del token de renovación, en días |
| `APIPokemonConfig:UrlPokemon` | URL base de PokeAPI |
| `AllowedOrigins` | Orígenes permitidos por CORS |

### 2. Base de datos

Los comandos `dotnet ef` usan la conexión escrita en `Infrastructure/AppDbContextFactory.cs`, no la del paso anterior. Ajústala a tu entorno y ejecuta:

```powershell
dotnet ef database update --project Infrastructure --startup-project PokemonBattleAPI
```

### 3. Arranque

```powershell
dotnet run --project PokemonBattleAPI --launch-profile http
```

Swagger queda disponible en `http://localhost:5027/swagger`.

## Importar los datos

Todos los endpoints, salvo los de `Auth`, requieren un token. Regístrate en `POST /api/v1/Auth/register`, inicia sesión en `POST /api/v1/Auth/login` y usa el token recibido en el botón **Authorize** de Swagger.

Después ejecuta las importaciones **en este orden**, porque cada una depende de las anteriores. Todas son `POST` bajo `/api/v1/Migration`:

| Orden | Endpoint | Cuerpo |
|---|---|---|
| 1 | `/RegisterGenerations` | — |
| 2 | `/RegisterTypes` | — |
| 3 | `/RegisterTypeDamages` | — |
| 4 | `/RegisterMoveTargets` | — |
| 5 | `/RegisterMoves` | `{ "skip": 1, "take": 920 }` |
| 6 | `/RegisterSpecies` | `{ "skip": 1, "take": 1025 }` |
| 7 | `/RegisterPokemonTypes` | `{ "skip": 1, "take": 1025 }` |
| 8 | `/RegisterPokemonMoves` | `{ "skip": 1, "take": 1025 }` |

`skip` y `take` son el **primer y el último id** de PokeAPI, ambos incluidos. Los máximos de la tabla corresponden a diciembre de 2026. Los pasos 5 a 8 pueden tardar varios minutos; si prefieres peticiones más cortas, divide el rango.

### Resultado

```json
{
  "message": "Creados: 919, ya existentes: 0, fallidos: 1",
  "succeeded": false,
  "created": 919,
  "skipped": 0,
  "failures": [{ "id": 206, "reason": "..." }]
}
```

- `created`, `skipped` y `failures` cuentan ids de PokeAPI, no filas de la base de datos.
- Los datos se guardan en bloques de 50. Un id que falla no impide guardar los demás.
- Repetir una importación omite lo que ya existe, así que basta con lanzarla de nuevo para completar los fallidos.
- No lances la misma importación dos veces a la vez: podría crear duplicados.

### Respuestas dañadas de PokeAPI

A veces PokeAPI responde `200 OK` sin el recurso pedido, solo con `{"status":200,"message":"OK"}`. El cliente lo detecta comprobando el id y reintenta hasta 4 veces, alternando la URL con y sin barra final. También reintenta los errores de red, los 429 y los 5xx.

## Endpoints

| Método | Ruta | Descripción |
|---|---|---|
| POST | `/api/v1/Auth/register` | Registrar usuario |
| POST | `/api/v1/Auth/login` | Obtener token de acceso y de renovación |
| POST | `/api/v1/Auth/refresh` | Renovar la sesión; devuelve los dos tokens nuevos |
| POST | `/api/v1/Auth/logout` | Cerrar la sesión |
| GET | `/api/v1/Users/me` | Perfil del usuario conectado |
| POST | `/api/v1/PokemonSpecies/list` | Listado con filtros y paginación |
| GET | `/api/v1/PokemonSpecies/{id}` | Detalle de un Pokémon |
| GET | `/api/v1/PokemonSpecies/{id}/moves` | Movimientos que puede aprender |
| GET | `/api/v1/PokemonSpecies/{id}/effectiveness` | Debilidades, resistencias, inmunidades y fortalezas |
| GET | `/api/v1/Generations/combo` | Generaciones |
| GET | `/api/v1/Types/combo` | Tipos |
| GET | `/api/v1/Teams/myteam` | Equipos del usuario |
| POST | `/api/v1/Teams` | Crear equipo |
| PATCH | `/api/v1/Teams` | Elegir el equipo activo |
| PUT | `/api/v1/Teams/{id}` | Renombrar un equipo |
| DELETE | `/api/v1/Teams/{id}` | Borrar un equipo |
| PUT | `/api/v1/Teams/{id}/pokemons/{order}/moves` | Elegir de 1 a 4 movimientos de un Pokémon |
| GET | `/api/v1/TeamPokemons/{id}` | Pokémon de un equipo, con estadísticas, tipos y movimientos |
| POST | `/api/v1/TeamPokemons` | Asignar los 6 Pokémon de un equipo |

En el listado, `skip` es cuántos resultados saltar y `take` cuántos devolver (debe ser mayor que 0).

## Pendiente

- El listado de Pokémon no tiene un orden definido, lo que afecta a la paginación.
- Las evoluciones y el color de los tipos no se importan.
- Faltan pruebas automatizadas.
- Lógica de batalla.

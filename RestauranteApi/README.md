# RestauranteApi – API REST con SQLite, EF Core y JWT

API RESTful en **C# / ASP.NET Core (.NET 10)** para administrar los **clientes**, **meseros**, **mesas** y **reservas** de un restaurante, con:

- Base de datos relacional **SQLite** (`RestauranteDB.db`, creada automáticamente al iniciar).
- Persistencia con **Entity Framework Core** (`Modelos/` y `Datos/RestauranteDbContext.cs`) y **repositorios**.
- Seguridad con **JWT** (autenticación sin sesión) y **roles**: `ADMIN`, `MESERO`, `CLIENTE`.
- Validación de datos y **manejo centralizado de errores**.
- Pruebas documentadas en **Postman** (`Postman/RestauranteApi.postman_collection.json`).

## Dominio del proyecto

El proyecto está basado en un restaurante. Los clientes realizan reservas en mesas; los meseros atienden las mesas asignadas y registran la asistencia. Los requisitos técnicos de la rúbrica se aplican a este dominio.

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- Postman

## Instalación y ejecución

### 1. Ejecutar la API

La API crea el archivo SQLite, sus tablas y estos usuarios de prueba si la base aún no tiene usuarios:

| Rol | Correo | Clave |
|---|---|---|
| ADMIN | admin@restaurante.com | Admin123* |
| MESERO (mesas 1, 2 y 3) | carlos@restaurante.com | Mesero123* |
| MESERO (mesas 4 y 5) | lucia@restaurante.com | Mesero123* |
| CLIENTE | juan@correo.com | Cliente123* |

```
dotnet restore
dotnet run
```

La API queda en `http://localhost:5000`.
La cadena de conexión predeterminada está en `appsettings.json`. Para usar otra ubicación, cambiar `ConnectionStrings:RestauranteDB`, por ejemplo: `Data Source=C:\datos\RestauranteDB.db`.

Para recrear manualmente la base de datos con los datos de prueba, ejecutar `BaseDatos/script-bdrestaurante-sqlite.sql` con una herramienta compatible con SQLite, como `sqlite3`. El script elimina las tablas existentes.

### 2. Probar con Postman

1. Importar `Postman/RestauranteApi.postman_collection.json`.
2. Ejecutar las carpetas **en orden** (01 → 05) o toda la colección con **Run collection**.
3. Los logins guardan el token solo; cada petición ya usa el token del rol que corresponde.

## Persistencia: Entity Framework Core y SQLite

El esquema se crea al iniciar la API mediante `EnsureCreated`. Los datos iniciales se agregan en `Datos/InicializadorBaseDatos.cs`.

Para regenerar las clases desde una base SQLite existente, instalar la herramienta `dotnet-ef` y ejecutar:

```
dotnet ef dbcontext scaffold "Data Source=RestauranteDB.db" Microsoft.EntityFrameworkCore.Sqlite --output-dir Modelos --context-dir Datos --context RestauranteDbContext --no-onconfiguring --force
```

`--no-onconfiguring` evita que la cadena de conexión quede escrita en el código: se toma de `appsettings.json` en `Program.cs`.

## Seguridad (JWT y roles)

1. El usuario inicia sesión en `POST /api/auth/login` y recibe un **token JWT**.
2. En cada petición envía el encabezado `Authorization: Bearer <token>`.
3. El token lleva su rol (`rol`) y, según el caso, su `clienteId` o `meseroId`. No se guarda sesión en el servidor.
4. Las claves se guardan encriptadas con **BCrypt**; nunca en texto plano.

| Rol | Puede |
|---|---|
| **ADMIN** | Gestionar clientes, meseros y mesas; ver y crear cualquier reserva |
| **MESERO** | Ver las reservas de sus mesas (sus clientes asignados), consultar un cliente y registrar la asistencia |
| **CLIENTE** | Registrarse, reservar, modificar o cancelar sus reservas y ver su historial |

## Endpoints

### Autenticación (pública)

| Método | Ruta | Descripción |
|---|---|---|
| POST | `/api/auth/login` | Inicia sesión y devuelve el token |
| POST | `/api/auth/registro` | El cliente crea su cuenta |

### Clientes

| Método | Ruta | Rol | Descripción |
|---|---|---|---|
| GET | `/api/clientes` | ADMIN | Lista los clientes |
| GET | `/api/clientes/{dni}` | ADMIN, MESERO | Consulta un cliente |
| POST | `/api/clientes` | ADMIN | Registra un cliente sin cuenta (ej. reserva por teléfono) |
| PUT | `/api/clientes/{dni}` | ADMIN | Cambia nombre y teléfono |
| DELETE | `/api/clientes/{dni}` | ADMIN | Elimina el cliente si no tiene reservas |

### Meseros (solo ADMIN)

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/meseros` | Lista los meseros con sus mesas |
| GET | `/api/meseros/{id}` | Consulta un mesero |
| POST | `/api/meseros` | Registra un mesero y su usuario |
| PUT | `/api/meseros/{id}` | Cambia nombre y teléfono |

### Mesas

| Método | Ruta | Rol | Descripción |
|---|---|---|---|
| GET | `/api/mesas` | Todos | Lista las mesas |
| GET | `/api/mesas?fechaHora=2030-12-10T20:00:00` | Todos | Solo las mesas libres a esa hora |
| GET | `/api/mesas/{numero}` | Todos | Consulta una mesa |
| POST | `/api/mesas` | ADMIN | Registra una mesa (y su mesero) |
| PUT | `/api/mesas/{numero}` | ADMIN | Cambia capacidad o mesero asignado |

### Reservas

| Método | Ruta | Rol | Descripción |
|---|---|---|---|
| GET | `/api/reservas` | ADMIN | Lista todas las reservas |
| GET | `/api/reservas/mis-reservas` | CLIENTE | Historial del cliente |
| GET | `/api/reservas/asignadas` | MESERO | Reservas pendientes de sus mesas |
| GET | `/api/reservas/{id}` | Todos* | Consulta una reserva |
| POST | `/api/reservas` | ADMIN, CLIENTE | Crea una reserva |
| PUT | `/api/reservas/{id}` | ADMIN, CLIENTE* | Cambia fecha y cantidad de personas |
| DELETE | `/api/reservas/{id}` | ADMIN, CLIENTE* | Cancela (estado `Cancelada`) |
| PATCH | `/api/reservas/{id}/asistencia` | ADMIN, MESERO* | Registra la asistencia (estado `Finalizada`) |

\* El CLIENTE solo accede a sus reservas y el MESERO solo a las de sus mesas; si no, responde **403**.

## Reglas de negocio y validaciones

- **Data Annotations** en los DTOs: `[Required]`, `[StringLength]`, `[Range]`, `[RegularExpression]`, `[EmailAddress]`.
- DNI de 8 números; no se repiten DNI ni correos.
- La reserva debe ser a futuro, la mesa debe existir y tener capacidad suficiente.
- Una mesa no puede tener dos reservas confirmadas con menos de 2 horas de diferencia.
- Solo se modifica, cancela o registra asistencia de una reserva `Confirmada`.
- No se elimina un cliente que tiene reservas.

## Manejo de errores

Todos los errores usan el mismo formato:

```json
{ "estado": 404, "mensaje": "La mesa número 999 no existe." }
```

Los errores de validación incluyen además la lista `errores`.

| Origen | Código | Ejemplo |
|---|---|---|
| Validación de DTO | 400 | DNI con letras |
| `ReglaNegocioException` | 400 | Fecha pasada, mesa pequeña |
| Sin token / token inválido, `CredencialesInvalidasException` | 401 | Clave incorrecta |
| Rol sin permiso, `AccesoDenegadoException` | 403 | Cliente que ve la reserva de otro |
| `RecursoNoEncontradoException` | 404 | Mesa inexistente |
| `ConflictoException`, `DbUpdateException` | 409 | DNI repetido, mesa ocupada |
| Cualquier otra | 500 | Error inesperado |

## Estructura del proyecto

```
RestauranteApi/
  BaseDatos/      script-bdrestaurante-sqlite.sql
  Postman/        Colección de pruebas
  Constantes/     Roles, EstadosReserva, ReglasNegocio
  Controllers/    Auth, Clientes, Meseros, Mesas, Reservas -> reciben las peticiones HTTP
  Datos/          RestauranteDbContext (EF Core) e InicializadorBaseDatos (datos de prueba)
  Dtos/           Requests (con validaciones) y Responses
  Excepciones/    Excepciones de negocio
  Middlewares/    ManejoErroresMiddleware, RespuestaError
  Modelos/        Entidades: Cliente, Mesero, Mesa, Reserva y Usuario
  Repositorios/   Acceso a datos con EF Core
  Seguridad/      JWT (ServicioToken), BCrypt (Claves), UsuarioActual
  Servicios/      Reglas de negocio
  Program.cs      Configuración: BD, JWT, inyección de dependencias, pipeline
```

Flujo de una petición: **Middleware de errores → Autenticación JWT → Autorización por rol → Controller → Servicio → Repositorio → SQLite**.

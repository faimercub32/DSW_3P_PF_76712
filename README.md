# DSW_3P_PF_76712 | E-commerce REST API

API REST para una tienda en línea. Usa ASP.NET Core Web API en .NET 10, C#, Entity Framework Core y SQL Server. Las entidades del catálogo permiten configurar el giro de la tienda a través de la API.

## Ejecutar localmente

Necesitas el SDK de .NET 10 y una instancia de SQL Server. Los comandos usan PowerShell e ilustran una instancia local de SQL Server Express con autenticación de Windows. Ajusta el servidor y el nombre de la base si tu instalación es distinta.

```powershell
dotnet restore
dotnet tool restore
dotnet user-secrets set 'ConnectionStrings:SqlServerConnection' 'Server=.\SQLEXPRESS;Database=DSW_3P_PF_76712;Trusted_Connection=True;TrustServerCertificate=True'

$jwtKey = [Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
dotnet user-secrets set 'Jwt:Key' $jwtKey

$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet tool run dotnet-ef database update
dotnet run --launch-profile http
```

En el perfil HTTP la API escucha en `http://localhost:5186`. Swagger UI está en `/swagger` y el contrato OpenAPI en `/openapi/v1.json` cuando el entorno es Development. En Swagger, inicia sesión y pega el valor de `token` en **Authorize**.

### Cuenta de administrador

El registro público asigna el rol `Cliente`. Las contraseñas nuevas deben tener entre 3 y 128 caracteres, tanto para clientes como para el administrador inicial. Para dar de alta una cuenta administrativa, detén la API, configura su correo y contraseña y vuelve a iniciarla después de aplicar las migraciones. La API crea la cuenta la primera vez que encuentra ese correo. Conserva la contraseña existente en reinicios posteriores.

```powershell
dotnet user-secrets set 'Administrador:Correo' '<correo del administrador>'
$adminPassword = Read-Host 'Contraseña del administrador' -MaskInput
dotnet user-secrets set 'Administrador:Password' $adminPassword
Remove-Variable adminPassword
dotnet run --launch-profile http
```

Fuera de desarrollo puedes configurar `ConnectionStrings__SqlServerConnection`, `Jwt__Key` y, para crear la cuenta inicial, `Administrador__Correo` y `Administrador__Password`. Los tokens expiran en 60 minutos por defecto. Para ajustar CORS, usa `Cors:Origenes` o variables como `Cors__Origenes__0`. Los orígenes locales predeterminados usan los puertos 5173 y 3000.

## Contrato HTTP

Envía JSON en el cuerpo de las solicitudes de escritura y el encabezado `Authorization: Bearer <token>` en las rutas protegidas. Swagger muestra los DTO y los tipos de respuesta.

| Método | Ruta | Acceso |
| --- | --- | --- |
| POST | `/api/auth/registro`, `/api/auth/login` | Público |
| GET | `/api/auth/perfil` | Autenticado |
| GET | `/api/categorias`, `/api/categorias/{id}` | Público |
| POST | `/api/categorias` | Administrador |
| PUT, DELETE | `/api/categorias/{id}` | Administrador |
| GET | `/api/productos`, `/api/productos/{id}` | Público |
| POST | `/api/productos` | Administrador |
| PUT, DELETE | `/api/productos/{id}` | Administrador |
| GET, POST | `/api/direcciones` | Cliente |
| GET, PUT, DELETE | `/api/direcciones/{id}` | Cliente propietario |
| PATCH | `/api/direcciones/{id}/predeterminada` | Cliente propietario |
| GET | `/api/carrito` | Cliente |
| POST | `/api/carrito/items` | Cliente |
| PUT, DELETE | `/api/carrito/items/{productoId}` | Cliente |
| GET | `/api/pedidos`, `/api/pedidos/{id}` | Cliente propietario |
| POST | `/api/pedidos/checkout` | Cliente |
| PATCH | `/api/pedidos/{id}/cancelar` | Cliente propietario |
| GET | `/api/admin/pedidos`, `/api/admin/pedidos/{id}`, `/api/admin/pedidos/resumen` | Administrador |
| PATCH | `/api/admin/pedidos/{id}/estado` | Administrador |

- **Catálogo.** Filtra con `GET /api/productos?categoriaId=1&busqueda=teclado`. La desactivación es lógica. El catálogo público muestra productos activos dentro de categorías activas.
- **Direcciones.** La primera se vuelve predeterminada. Al elegir otra se desmarca la anterior. Si borras la predeterminada y quedan otras, la API elige la más antigua.
- **Carrito.** El `POST` recibe `{ "productoId": 1, "cantidad": 2 }` y suma unidades al artículo. El `PUT` recibe `{ "cantidad": 3 }` y fija la cantidad. El backend calcula el subtotal, el envío y el total. El envío cuesta $99 por debajo de $999 de subtotal y es gratuito a partir de $999. El carrito vacío devuelve todos los importes en cero.
- **Checkout.** Recibe `{ "direccionId": 1 }`. La API valida propiedad, disponibilidad y precio actual, guarda el pedido con su folio y una copia de los datos de envío y de cada producto, descuenta existencias y vacía el carrito dentro de una transacción.
- **Pedidos.** El administrador avanza por `Pendiente → Pagado → Enviado → Entregado` enviando, por ejemplo, `{ "estado": "Pagado" }`. Puede cancelar pedidos pendientes o pagados. El cliente puede cancelar sus pedidos pendientes. La cancelación repone el stock una vez. El listado administrativo acepta `?estado=Pagado`. `totalVentas` suma pedidos pagados, enviados y entregados.
- **Errores.** La API devuelve `400` para datos inválidos, `401` cuando falta autenticación válida, `403` por permisos o propiedad, `404` para recursos inexistentes y `409` por conflictos como correo duplicado, stock insuficiente o una transición inválida.

## Postman

Importa la [colección](postman/DSW_3P_PF_76712.postman_collection.json) y el [entorno local](postman/Local.postman_environment.json). Selecciona el entorno, ajusta `baseUrl` si corresponde y rellena los valores locales de `adminCorreo` y `adminPassword`. Ejecuta la colección de principio a fin sobre una base de desarrollo. La colección crea clientes y productos de prueba, guarda los JWT localmente y verifica respuestas exitosas, acceso por rol y propiedad, errores de stock y atomicidad de checkout.

## Estructura

| Carpeta | Responsabilidad |
| --- | --- |
| `Controllers/` | Endpoints, autorización y respuestas HTTP |
| `Service/` | Interfaces y reglas de negocio |
| `Repositories/` | Interfaces de persistencia, consultas y transacciones |
| `Models/` y `DTOs/` | Entidades y contratos de entrada y salida |
| `Data/` y `Migrations/` | Contexto, restricciones y migración de EF Core |

`Program.cs` registra las dependencias, JWT Bearer, CORS y Swagger. Las contraseñas se guardan con el hasher de ASP.NET Core Identity. La base exige correo y folio únicos, un carrito por cliente y una única dirección predeterminada por usuario. Las operaciones que modifican stock, carrito o estado de pedido usan transacciones con aislamiento serializable.

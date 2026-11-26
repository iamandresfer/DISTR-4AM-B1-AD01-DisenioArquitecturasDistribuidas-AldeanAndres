# AD01 - Aplicaciones Distribuidas: Comercio Multibodega

Implementacion de tres microservicios independientes con **ASP.NET Core Web API** (`net10.0`), **Entity Framework Core** y **SQL Server**, siguiendo el patron del proyecto de referencia `Libro.Api`.

Cada microservicio es una API REST independiente, con su propia base de datos, su propio `DbContext` y controladores CRUD por entidad. No se usan DTOs, repositorios, capas de servicio, AutoMapper, FluentValidation, Docker ni llamadas HTTP entre servicios.

---

## 1. Arquitectura

| Microservicio | Proyecto | Base de datos | Entidades |
|---------------|----------|---------------|-----------|
| Catalogo | `Catalogo.Api` | `AD01CatalogoDB` | `Categoria`, `Marca`, `Producto` |
| Inventario | `Inventario.Api` | `AD01InventarioDB` | `Bodega`, `Existencia`, `MovimientoInventario`, `ReservaStock` |
| Pedidos | `Pedidos.Api` | `AD01PedidoDB` | `Cliente`, `Pedido`, `DetallePedido` |

Las bases de datos y su esquema **ya existen**. La aplicacion **no** ejecuta migraciones ni `EnsureCreated()`. Las entidades se mapean con DataAnnotations y atributos `[Table]` / `[Column]`.

---

## 2. Requisitos

- .NET SDK 10
- SQL Server local con las bases `AD01CatalogoDB`, `AD01InventarioDB` y `AD01PedidoDB`
- Postman (opcional, para ejecutar la coleccion)

Cadenas de conexion (`appsettings.json` de cada proyecto):

```json
"DefaultConnection": "Server=localhost;Database=AD01CatalogoDB;Trusted_Connection=true;TrustServerCertificate=true;"
"DefaultConnection": "Server=localhost;Database=AD01InventarioDB;Trusted_Connection=true;TrustServerCertificate=true;"
"DefaultConnection": "Server=localhost;Database=AD01PedidoDB;Trusted_Connection=true;TrustServerCertificate=true;"
```

---

## 3. Como ejecutar

Desde la carpeta raiz, en tres terminales distintas:

```powershell
dotnet run --project Catalogo.Api   --launch-profile http
dotnet run --project Inventario.Api --launch-profile http
dotnet run --project Pedidos.Api    --launch-profile http
```

Compilar toda la solucion:

```powershell
dotnet build AD01-Distribuidas.slnx
```

### Puertos y Swagger

| Microservicio | HTTP | HTTPS | Swagger |
|---------------|------|-------|---------|
| Catalogo | `http://localhost:5290` | `https://localhost:7233` | `http://localhost:5290/swagger/index.html` |
| Inventario | `http://localhost:5115` | `https://localhost:7213` | `http://localhost:5115/swagger/index.html` |
| Pedidos | `http://localhost:5001` | `https://localhost:7036` | `http://localhost:5001/swagger/index.html` |

> Swagger solo se habilita en entorno `Development`.

---

## 4. Endpoints CRUD

Cada entidad expone el CRUD completo: `GET`, `GET /{id}`, `POST`, `PUT /{id}` y `DELETE /{id}`.

### Catalogo.Api

| Entidad | Ruta base |
|---------|-----------|
| `Categoria` | `/api/categorias` |
| `Marca` | `/api/marcas` |
| `Producto` | `/api/productos` |

### Inventario.Api

| Entidad | Ruta base |
|---------|-----------|
| `Bodega` | `/api/bodegas` |
| `Existencia` | `/api/existencias` |
| `MovimientoInventario` | `/api/movimientosinventario` |
| `ReservaStock` | `/api/reservasstock` |

### Pedidos.Api

| Entidad | Ruta base |
|---------|-----------|
| `Cliente` | `/api/clientes` |
| `Pedido` | `/api/pedidos` |
| `DetallePedido` | `/api/detallespedido` |

### Codigos HTTP

| Codigo | Situacion |
|--------|-----------|
| `200 OK` | Consulta exitosa |
| `201 Created` | Recurso creado (con cabecera `Location`) |
| `204 No Content` | Actualizacion o eliminacion exitosa |
| `400 Bad Request` | Datos invalidos, claves foraneas inexistentes o conflicto de integridad |
| `404 Not Found` | Recurso no encontrado |

---

## 5. Regla de negocio: `Subtotal` y `Total`

- La columna `DetallePedido.Subtotal` es **calculada por SQL Server**: `([Cantidad] * [PrecioUnitario])`. En EF Core esta marcada con `[DatabaseGenerated(DatabaseGeneratedOption.Computed)]`.
- Al crear un `Pedido`, el `Total` se inicializa en `0`.
- Al **crear**, **actualizar** o **eliminar** un `DetallePedido`, el controlador recalcula `Pedido.Total` sumando los `Subtotal` de todos sus detalles.
- `PUT /api/pedidos/{id}` **no confia** en el `Total` enviado por el cliente: lo recalcula desde `DetallePedido`.

Ejemplo: un detalle de `Cantidad = 2` y `PrecioUnitario = 250.00` produce `Subtotal = 500.00` y actualiza el `Total` del pedido a `500.00`.

---

## 6. Postman

Archivos incluidos:

- `Postman/AD01-Distribuidas.postman_collection.json`
- `Postman/AD01-Distribuidas.postman_environment.json`

Pasos:

1. Importar la coleccion y el environment en Postman.
2. Seleccionar el environment **AD01 Distribuidas - Local**.
3. Ejecutar la coleccion con **Run collection**.

La coleccion incluye:

- Carpetas por servicio: `Catalogo.Api`, `Inventario.Api`, `Pedidos.Api`.
- Una carpeta final `Limpieza` que elimina los datos creados y deja las bases vacias.
- Pruebas basicas de codigo de estado (`200`, `201`, `204`, `400`, `404`).
- Pruebas de negocio: `Total` inicial en `0`, `Subtotal` calculado, y recálculo de `Total` al crear, actualizar y eliminar detalles.
- Tiempo de respuesta menor a `2000 ms` en consultas de listado.

> La coleccion usa variables de entorno (`catalogoUrl`, `inventarioUrl`, `pedidosUrl`) y guarda los IDs creados para encadenar las peticiones.

---

## 7. Estructura del repositorio

```
AD01-Distribuidas/
|-- AD01-Distribuidas.slnx
|-- Catalogo.Api/
|   |-- Controllers/   (Categorias, Marcas, Productos)
|   |-- Data/          (CatalogoDBContext)
|   |-- Models/        (Categoria, Marca, Producto)
|   |-- Program.cs
|   `-- appsettings.json
|-- Inventario.Api/
|   |-- Controllers/   (Bodegas, Existencias, MovimientosInventario, ReservasStock)
|   |-- Data/          (InventarioDBContext)
|   |-- Models/        (Bodega, Existencia, MovimientoInventario, ReservaStock)
|   |-- Program.cs
|   `-- appsettings.json
|-- Pedidos.Api/
|   |-- Controllers/   (Clientes, Pedidos, DetallesPedido)
|   |-- Data/          (PedidosDBContext)
|   |-- Models/        (Cliente, Pedido, DetallePedido)
|   |-- Program.cs
|   `-- appsettings.json
|-- Postman/
|   |-- AD01-Distribuidas.postman_collection.json
|   `-- AD01-Distribuidas.postman_environment.json
`-- README.md
```

---

## 8. Criterios de exito

1. Los tres microservicios compilan y arrancan sin errores.
2. Cada microservicio expone su Swagger con todos los endpoints CRUD.
3. Cada entidad responde correctamente en `GET`, `GET /{id}`, `POST`, `PUT /{id}` y `DELETE /{id}`.
4. Se devuelven los codigos `200`, `201`, `204`, `400` y `404` segun corresponda.
5. Las claves foraneas invalidas y los conflictos de integridad se manejan con `400` (sin exponer errores internos).
6. `DetallePedido.Subtotal` y `Pedido.Total` se calculan correctamente.
7. La coleccion de Postman se ejecuta completa con **todas las pruebas en verde**.
8. Las bases de datos quedan sin datos de prueba despues de ejecutar la carpeta `Limpieza`.

---

## 9. Notas tecnicas

- No se usan migraciones de EF Core: el esquema ya existe en SQL Server.
- No se usa `OnModelCreating`: el mapeo se resuelve con DataAnnotations.
- Los errores de `SaveChanges` se capturan con `DbUpdateException` y se traducen a `400 Bad Request` con un mensaje descriptivo.
- Los comentarios del codigo usan identificadores entre comillas simples, por ejemplo `'Pedido'`, `'DetallePedido'`, `'PedidosDBContext'`.

---

## 10. Reglas de llaves foraneas

Las restricciones **fisicas** existen en SQL Server y todas usan `NO_ACTION` como accion de eliminacion:

| Base de datos | Tabla hija | Columna hija | Referencia |
|---------------|------------|--------------|------------|
| `AD01CatalogoDB` | `Producto` | `IdCategoria` | `Categoria.IdCategoria` |
| `AD01CatalogoDB` | `Producto` | `IdMarca` | `Marca.IdMarca` |
| `AD01InventarioDB` | `Existencia` | `IdBodega` | `Bodega.IdBodega` |
| `AD01InventarioDB` | `MovimientoInventario` | `IdBodega` | `Bodega.IdBodega` |
| `AD01InventarioDB` | `ReservaStock` | `IdBodega` | `Bodega.IdBodega` |
| `AD01PedidoDB` | `Pedido` | `IdCliente` | `Cliente.IdCliente` |
| `AD01PedidoDB` | `DetallePedido` | `IdPedido` | `Pedido.IdPedido` |

Las referencias **logicas** cruzan bases de datos, por lo que no tienen un `FOREIGN KEY` fisico:

| Tabla hija | Columna hija | Referencia logica |
|------------|--------------|-------------------|
| `Existencia` | `IdProducto` | `AD01CatalogoDB.Producto.IdProducto` |
| `MovimientoInventario` | `IdProducto` | `AD01CatalogoDB.Producto.IdProducto` |
| `ReservaStock` | `IdProducto` | `AD01CatalogoDB.Producto.IdProducto` |
| `DetallePedido` | `IdProducto` | `AD01CatalogoDB.Producto.IdProducto` |

Consideraciones:

- Una FK fisica `NO_ACTION` impide borrar un registro padre mientras existan hijos. El controlador traduce la `DbUpdateException` resultante en `400 Bad Request` con un mensaje descriptivo.
- Una FK logica no puede ser enforzada por SQL Server porque la tabla referenciada vive en otra base. **No se resuelve con llamadas HTTP entre servicios**: la practica no lo exige y las restricciones del trabajo lo excluyen. La dependencia se documenta y el valor se valida con DataAnnotations (`[Range(1, int.MaxValue)]`).
- Los controladores de `Pedidos.Api` validan explicitamente la existencia de `IdCliente` e `IdPedido` con `AnyAsync` antes de insertar, y devuelven `400` si no existen.

---

## 11. Evidencia de pruebas

### Coleccion de Postman

- Coleccion: `Postman/AD01-Distribuidas.postman_collection.json`
- Environment: `Postman/AD01-Distribuidas.postman_environment.json`
- Resultado de Newman en JSON: `Postman/newman-report.json`
- Reporte HTML generado a partir de ese resultado: `Postman/newman-report.html`

Resultado de la ejecucion:

| Metrica | Valor |
|---------|-------|
| Requests ejecutadas | 38 |
| Scripts de prueba | 38 |
| Aserciones | 51 |
| Fallos | 0 |

### Prueba funcional adicional

Se ejecuto un recorrido completo por HTTP cubriendo los 10 controladores: **40 comprobaciones correctas, 0 fallos**. Incluye el flujo de calculo de totales:

| Paso | Resultado esperado | Resultado obtenido |
|------|--------------------|--------------------|
| Crear pedido | `Total = 0` | `0` |
| Crear detalle (`2 x 250.00`) | `Subtotal = 500.00` | `500.00` |
| Consultar pedido | `Total = 500.00` | `500.00` |
| Actualizar detalle a `3` | `Total = 750.00` | `750.00` |
| Eliminar detalle | `Total = 0` | `0` |

### Compilacion

`dotnet build AD01-Distribuidas.slnx` → **compilacion correcta, 0 errores**.

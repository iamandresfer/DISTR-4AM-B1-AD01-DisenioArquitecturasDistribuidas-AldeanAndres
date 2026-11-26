# Guia de pruebas en Swagger

Bodies JSON listos para pegar en **Swagger UI** de cada microservicio.
Los `GET` y `DELETE` **no llevan body**: solo se indica el `id` en la ruta.

## Orden recomendado de creacion (por claves foraneas)

1. **Catalogo.Api:** `Categoria` -> `Marca` -> `Producto`
2. **Inventario.Api:** `Bodega` -> `Existencia` / `MovimientoInventario` / `ReservaStock` (usan el `idProducto` de Catalogo)
3. **Pedidos.Api:** `Cliente` -> `Pedido` -> `DetallePedido` (usa el `idProducto` de Catalogo)

> Los IDs son autoincrementales. Usa el `id` que devuelve cada `POST` en los `PUT`, `GET` y `DELETE`.

---

# 1. Catalogo.Api

Swagger: `http://localhost:5290/swagger/index.html`

## 1.1 Categoria - `/api/categorias`

### POST (crear)
```json
{
  "nombre": "Tecnologia",
  "descripcion": "Productos tecnologicos",
  "estado": true
}
```

### PUT (actualizar) - `/api/categorias/{id}`
```json
{
  "idCategoria": 1,
  "nombre": "Tecnologia",
  "descripcion": "Productos tecnologicos actualizados",
  "estado": true
}
```

## 1.2 Marca - `/api/marcas`

### POST (crear)
```json
{
  "nombre": "Samsung",
  "paisOrigen": "Corea del Sur",
  "estado": true
}
```

### PUT (actualizar) - `/api/marcas/{id}`
```json
{
  "idMarca": 1,
  "nombre": "Samsung",
  "paisOrigen": "Corea del Sur",
  "estado": true
}
```

## 1.3 Producto - `/api/productos`

### POST (crear)
```json
{
  "idCategoria": 1,
  "idMarca": 1,
  "nombre": "Monitor Samsung 24 pulgadas",
  "sku": "MON-SAM-24",
  "precio": 250.00,
  "estado": true
}
```

### PUT (actualizar) - `/api/productos/{id}`
```json
{
  "idProducto": 1,
  "idCategoria": 1,
  "idMarca": 1,
  "nombre": "Monitor Samsung 24 pulgadas",
  "sku": "MON-SAM-24",
  "precio": 275.00,
  "estado": true
}
```

---

# 2. Inventario.Api

Swagger: `http://localhost:5115/swagger/index.html` (o `https://localhost:7213/swagger/index.html`)

## 2.1 Bodega - `/api/bodegas`

### POST (crear)
```json
{
  "nombre": "Bodega Central",
  "ciudad": "Quito",
  "direccion": "Av. Amazonas y Colon",
  "estado": true
}
```

### PUT (actualizar) - `/api/bodegas/{id}`
```json
{
  "idBodega": 1,
  "nombre": "Bodega Central",
  "ciudad": "Quito",
  "direccion": "Av. Amazonas y Colon",
  "estado": true
}
```

## 2.2 Existencia - `/api/existencias`

> `idProducto` debe existir en Catalogo.Api. La combinacion `(idBodega, idProducto)` es unica.

### POST (crear)
```json
{
  "idProducto": 1,
  "idBodega": 1,
  "stock": 25
}
```

### PUT (actualizar) - `/api/existencias/{id}`
```json
{
  "idExistencia": 1,
  "idProducto": 1,
  "idBodega": 1,
  "stock": 30
}
```

## 2.3 MovimientoInventario - `/api/movimientosinventario`

> `tipo` es texto libre (ej. `ENTRADA`, `SALIDA`).

### POST (crear)
```json
{
  "idProducto": 1,
  "idBodega": 1,
  "tipo": "ENTRADA",
  "cantidad": 10,
  "fecha": "2026-11-09T10:00:00"
}
```

### PUT (actualizar) - `/api/movimientosinventario/{id}`
```json
{
  "idMovimiento": 1,
  "idProducto": 1,
  "idBodega": 1,
  "tipo": "SALIDA",
  "cantidad": 5,
  "fecha": "2026-11-09T11:00:00"
}
```

## 2.4 ReservaStock - `/api/reservasstock`

> `estado` por defecto es `RESERVADO`.

### POST (crear)
```json
{
  "idProducto": 1,
  "idBodega": 1,
  "cantidad": 5,
  "estado": "RESERVADO",
  "fechaCreacion": "2026-11-09T10:00:00"
}
```

### PUT (actualizar) - `/api/reservasstock/{id}`
```json
{
  "idReserva": 1,
  "idProducto": 1,
  "idBodega": 1,
  "cantidad": 3,
  "estado": "CONFIRMADO",
  "fechaCreacion": "2026-11-09T10:00:00"
}
```

---

# 3. Pedidos.Api

Swagger: `http://localhost:5001/swagger/index.html`

## 3.1 Cliente - `/api/clientes`

> `cedula` es unica.

### POST (crear)
```json
{
  "nombres": "Andres Aldean",
  "cedula": "1712345678",
  "correo": "andres@correo.com",
  "estado": true
}
```

### PUT (actualizar) - `/api/clientes/{id}`
```json
{
  "idCliente": 1,
  "nombres": "Andres Aldean",
  "cedula": "1712345678",
  "correo": "andres@correo.com",
  "estado": true
}
```

## 3.2 Pedido - `/api/pedidos`

> **No envies `total`**: al crear se inicializa en `0` y al actualizar se recalcula desde los detalles.

### POST (crear)
```json
{
  "idCliente": 1,
  "fecha": "2026-11-09T10:00:00",
  "estado": "PENDIENTE"
}
```

### PUT (actualizar) - `/api/pedidos/{id}`
```json
{
  "idPedido": 1,
  "idCliente": 1,
  "fecha": "2026-11-09T10:00:00",
  "estado": "CONFIRMADO"
}
```

## 3.3 DetallePedido - `/api/detallespedido`

> **No envies `subtotal`**: es una columna calculada por SQL Server (`cantidad * precioUnitario`).
> Al crear/actualizar/eliminar el detalle se recalcula automaticamente el `total` del pedido.

### POST (crear)
```json
{
  "idPedido": 1,
  "idProducto": 1,
  "cantidad": 2,
  "precioUnitario": 250.00
}
```

### PUT (actualizar) - `/api/detallespedido/{id}`
```json
{
  "idDetalle": 1,
  "idPedido": 1,
  "idProducto": 1,
  "cantidad": 3,
  "precioUnitario": 250.00
}
```

---

# 4. Ejemplos de respuesta esperada

## POST exitoso (201 Created) - ejemplo de `Producto`
```json
{
  "idProducto": 1,
  "idCategoria": 1,
  "idMarca": 1,
  "nombre": "Monitor Samsung 24 pulgadas",
  "sku": "MON-SAM-24",
  "precio": 250.00,
  "estado": true
}
```

## POST exitoso (201 Created) - ejemplo de `DetallePedido`
```json
{
  "idDetalle": 1,
  "idPedido": 1,
  "idProducto": 1,
  "cantidad": 2,
  "precioUnitario": 250.00,
  "subtotal": 500.00
}
```

## GET pedido despues de crear el detalle (200 OK)
```json
{
  "idPedido": 1,
  "idCliente": 1,
  "fecha": "2026-11-09T10:00:00",
  "total": 500.00,
  "estado": "PENDIENTE"
}
```

## Error de validacion o integridad (400 Bad Request)
```json
{
  "mensaje": "No se pudo registrar el producto. Verifique 'IdCategoria', 'IdMarca' y que el 'SKU' no exista."
}
```

## Recurso inexistente (404 Not Found)
Sin body (respuesta vacia).

# Ferretería Juanito

Tienda y administración de una ferretería: una aplicación web en ASP.NET MVC que consume su propia API, con SQL Server. Proyecto de mayo de 2025, revisado en diciembre de 2026.

![Tienda](docs/capturas/tienda.webp)

|  |  |
| --- | --- |
| ![Carrito](docs/capturas/carrito.webp) | ![Administración de productos](docs/capturas/productos.webp) |

**Hecho con** C#, ASP.NET MVC 5, ASP.NET Web API 2, Entity Framework 6, SQL Server y Bootstrap 5.

## Qué hace

| Cliente | Administrador |
| --- | --- |
| Ve los productos con su precio y existencia | Crea, edita y elimina productos |
| Arma un carrito, elige el tipo de pago y compra | Crea, edita y elimina usuarios, con su rol |
| Consulta sus compras anteriores | |

## Cómo está armado

```
Navegador ─► Aplicación web (MVC) ─► API (Web API + Entity Framework) ─► SQL Server
             pantallas y sesión      reglas y datos
```

La aplicación web no toca la base de datos: todo pasa por [`ClienteApi`](Sistema%20de%20Gestión%20Ferreteria%20Juanito/Servicios/ClienteApi.cs).

| Regla | Cómo se cumple |
| --- | --- |
| No se vende más de lo que hay, ni con dos compras a la vez | La API compara antes de descontar y `Producto.Stock` lleva `[ConcurrencyCheck]`: si cambió mientras tanto, no se guarda nada |
| El precio y el total no los decide el navegador | La web solo envía producto y cantidad; la API busca el precio y calcula |
| Una compra queda completa o no queda | Encabezado, detalle y existencias se guardan juntos |
| Las claves no se pueden leer | Se guarda un hash con sal (PBKDF2) y la API nunca lo devuelve |
| Cada quien ve solo lo suyo | Todas las pantallas piden sesión y [`SoloRol`](Sistema%20de%20Gestión%20Ferreteria%20Juanito/Seguridad/SoloRolAttribute.cs) separa cliente de administrador |
| Solo la aplicación web usa la API | Las dos comparten una llave que viaja en `X-Api-Key` |
| Las compras se conservan | No se puede borrar un usuario ni un producto que ya tenga alguna |

## Cómo probarlo

Necesitas Windows con [Visual Studio 2022](https://visualstudio.microsoft.com/) (carga de trabajo de ASP.NET, .NET Framework 4.7.2) y [SQL Server](https://www.microsoft.com/sql-server/sql-server-downloads); la edición Express alcanza.

1. Ejecuta [`BDGestionFJ.sql`](BDGestionFJ.sql) en SQL Server. Crea la base, el primer usuario y productos de ejemplo.
2. Abre `ApiGestion/ApiGestion.sln` e iníciala con F5. Si tu servidor no es `.\SQLEXPRESS`, cambia la cadena de conexión en su `Web.config`.
3. Abre `Sistema de Gestión Ferreteria Juanito.sln`, en la otra carpeta, e iníciala con F5. Si la API quedó en otro puerto, cambia `UrlApiGestion` en su `Web.config`.
4. Entra con `admin@gt` y la clave `Ferreteria2026`. Cámbiala en Usuarios y crea ahí un usuario con rol Cliente para comprar.

Los paquetes de NuGet se descargan al compilar. `LlaveApi` tiene que ser igual en los dos `Web.config`; la que viene es solo para desarrollo, así que usa una propia si lo publicas.

Si tenías la base de 2025, vuelve a crearla con este script: las claves anteriores ya no sirven.

## Qué se corrigió en diciembre de 2026

- Las compras no quedaban guardadas: la API las rechazaba y la web decía que todo había salido bien.
- Las claves se guardaban como texto y viajaban en la dirección de la petición.
- Un cliente podía abrir las pantallas de usuarios y productos, y la API respondía a cualquiera.
- El repositorio llevaba más de 1,500 archivos compilados y paquetes. Ahora solo lleva el código.

No tiene pruebas automáticas; cada cambio se compila en Windows con [GitHub Actions](.github/workflows/compilar.yml).

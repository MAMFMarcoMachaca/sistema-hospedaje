# Modulos de Clientes y Estadias

## Avance del 23/12/2026

Rama: feature/ef-core-sql.

Tecnologias:
- C# y ASP.NET Core.
- .NET 10.
- Entity Framework Core.
- SQL Server Express.

## Funcionalidades implementadas

### Clientes

- POST /api/Clientes
- GET /api/Clientes/{id}
- Validacion de campos.
- Proteccion contra documentos duplicados.
- Persistencia en SQL Server.

### Estadias

- POST /api/Estadias
- GET /api/Estadias/{id}
- PUT /api/Estadias/{id}/finalizar
- Registro de ingreso y salida.
- Conservacion de la tarifa al ingresar.
- Actualizacion del estado de la habitacion.
- Prevencion de doble ocupacion.
- Transacciones de base de datos.
- Relaciones entre clientes, habitaciones y estadias.

## Pruebas de clientes

| Prueba | Resultado |
|---|---|
| Registrar cliente | HTTP 201 |
| Consultar cliente | HTTP 200 |
| Documento duplicado | HTTP 409 |
| Regresion de habitaciones | HTTP 200 |

Resultado: 4/4 aprobadas.

## Pruebas de estadias

| Prueba | Resultado |
|---|---|
| Registrar estadia | HTTP 201 |
| Consultar estadia | HTTP 200 |
| Habitacion Ocupada | Correcto |
| Doble ocupacion | HTTP 409 |
| Cliente inexistente | HTTP 404 |
| Habitacion inexistente | HTTP 404 |
| Finalizar estadia | HTTP 200 |
| Habitacion Disponible | Correcto |
| Doble finalizacion | HTTP 409 |
| Persistencia final | Correcto |

Resultado: 10/10 aprobadas.

Total de la jornada: 14/14 pruebas funcionales.

## Configuracion de la base de datos

Sobre la base SistemaHospedaje existente, ejecutar:

sqlcmd -S ".\SQLEXPRESS" -E -C -I -d SistemaHospedaje -b -i ".\database\crear_tabla_estadias.sql"

La opcion -C se utiliza para el entorno local de desarrollo.

## Incidencias resueltas

- Configuracion QUOTED_IDENTIFIER para indices filtrados.
- Enumeracion de colecciones devueltas por la API en PowerShell.

## Pendientes

- Pruebas automatizadas con un framework de testing.
- Consultas y filtros adicionales.
- Calculo de importes de estadias.
- Pagos y facturacion.
- Autenticacion y autorizacion.
- Gestion de fechas y zonas horarias para produccion.
- Interfaz grafica.

Las pruebas se realizaron en un entorno local con datos ficticios.

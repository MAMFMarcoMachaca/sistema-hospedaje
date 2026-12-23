# Integracion SQL Server y Entity Framework Core

## Avance del 22/12/2026

- Rama: feature/ef-core-sql.
- Framework: .NET 10.
- SQL Server 2025 Express.
- Entity Framework Core SQL Server 10.0.14.
- Base de datos: SistemaHospedaje.
- DbContext: HospedajeDbContext.
- Configuracion local mediante User Secrets.
- GET Habitaciones conectado a SQL Server.
- Cinco tablas creadas mediante modelo_inicial.sql.

## Resultados

- Pruebas de regresion: 7/7 aprobadas.
- Pruebas fallidas: 0.
- GET Habitaciones: HTTP 200 con tres registros.
- Se modifico el precio de la habitacion 201
  de 40.00 a 42.00 directamente en SQL Server.
- La API devolvio el precio actualizado.
- Se restauro el precio a 40.00 y se verifico
  nuevamente mediante GET.
- Integracion comprobada manualmente.

## Reproduccion local

1. Crear la base de datos SistemaHospedaje.
2. Ejecutar database/modelo_inicial.sql una sola vez
   dentro de dicha base de datos.
3. Ejecutar database/datos_prueba_habitaciones.sql.
4. Configurar ConnectionStrings:Hospedaje
   mediante dotnet user-secrets.
5. Compilar y ejecutar la API.
6. Consultar GET /api/Habitaciones.

## Pendientes

- Disenar e implementar la tabla Estadias.
- Validar relaciones y restricciones.
- Implementar GET por ID.
- Implementar filtro por estado.
- Incorporar pruebas automatizadas.
- Actualizar README.
- Revisar HTTPS y certificados para produccion.
- Revisar los archivos de Clientes y DTOs pendientes.

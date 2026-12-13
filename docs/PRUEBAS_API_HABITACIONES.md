# Pruebas funcionales - API de habitaciones

## 1. Información general

- Proyecto: Sistema Hospedaje
- Autor: Marco Antonio Machaca Flores
- Fecha de ejecución: 12/12/2026
- Rama: feature/get-habitaciones
- Commit de referencia: 425f26c
- Tecnología: ASP.NET Core / .NET 10
- Servidor: Kestrel
- Entorno: Development
- Herramienta de pruebas: cURL
- URL base: http://localhost:5227

## 2. Objetivo

Verificar el comportamiento de la API de habitaciones
mediante peticiones HTTP válidas y no válidas,
comparando los resultados esperados con los obtenidos.

## 3. Alcance

Las pruebas se realizan sobre el endpoint GET de
habitaciones, utilizando datos simulados en memoria.

No existe todavía una conexión con SQL Server ni
operaciones de creación, actualización o eliminación.

## 4. Matriz de casos de prueba

| ID | Método | Ruta | Esperado | Obtenido | Estado |
|---|---|---|---|---|---|
| CP-001 | GET | /api/Habitaciones | 200 | 200 | Aprobado |
| CP-002 | GET | /api/habitaciones | 200 | 200 | Aprobado |
| CP-003 | GET | /api/Inexistente | 404 | 404 | Aprobado |
| CP-004 | POST | /api/Habitaciones | 405 | 405 | Aprobado |
| CP-005 | DELETE | /api/Habitaciones | 405 | 405 | Aprobado |
| CP-006 | GET | /api/Habitaciones/999 | 404 | 404 | Aprobado |
| CP-007 | GET | /api/Habitaciones?estado=Disponible | 200 sin filtro | 200 sin filtro | Aprobado |

## 5. Comandos de reproducción

Iniciar la API desde la raíz del repositorio:

    dotnet run --project .\src\SistemaHospedaje.Api

Ejecutar los siguientes comandos en otra terminal:

    curl.exe -i http://localhost:5227/api/Habitaciones

    curl.exe -i http://localhost:5227/api/habitaciones

    curl.exe -i http://localhost:5227/api/Inexistente

    curl.exe -i -X POST http://localhost:5227/api/Habitaciones

    curl.exe -i -X DELETE http://localhost:5227/api/Habitaciones

    curl.exe -i http://localhost:5227/api/Habitaciones/999

    curl.exe -i "http://localhost:5227/api/Habitaciones?estado=Disponible"

## 6. Evidencia de respuesta exitosa

HTTP/1.1 200 OK

Content-Type: application/json; charset=utf-8

Server: Kestrel

Respuesta JSON:

```json
[
  {
    "habitacionId": 1,
    "numero": 201,
    "tipo": "Matrimonial",
    "precioNoche": 40.00,
    "estado": "Disponible"
  },
  {
    "habitacionId": 2,
    "numero": 202,
    "tipo": "Simple",
    "precioNoche": 30.00,
    "estado": "Ocupada"
  },
  {
    "habitacionId": 3,
    "numero": 203,
    "tipo": "Doble",
    "precioNoche": 50.00,
    "estado": "Disponible"
  }
]
```

## 7. Evidencias de solicitudes no válidas

Ruta inexistente:

    HTTP/1.1 404 Not Found
    Content-Length: 0
    Server: Kestrel

Métodos POST y DELETE:

    HTTP/1.1 405 Method Not Allowed
    Content-Length: 0
    Server: Kestrel
    Allow: GET

## 8. Resumen de resultados

| Indicador | Resultado |
|---|---:|
| Casos ejecutados | 7 |
| Casos aprobados | 7 |
| Casos fallidos | 0 |
| Respuestas HTTP 200 | 3 |
| Respuestas HTTP 404 | 2 |
| Respuestas HTTP 405 | 2 |
| Porcentaje de aprobación | 100% |

## 9. Hallazgos y limitaciones

- La API devuelve tres habitaciones en formato JSON.
- Las rutas probadas funcionan independientemente
  del uso de mayúsculas o minúsculas.
- Las rutas inexistentes devuelven HTTP 404.
- Los métodos no permitidos devuelven HTTP 405.
- El encabezado Allow indica que GET está permitido.
- No existe una ruta de consulta por identificador.
- El parámetro estado todavía no realiza filtrado.
- Los datos son simulados y no persistentes.
- No se han implementado pruebas automatizadas.
- Está pendiente la configuración HTTPS local.

## 10. Mejoras futuras

- Implementar consulta de habitaciones por ID.
- Implementar filtrado por estado.
- Integrar SQL Server.
- Incorporar operaciones CRUD.
- Incorporar validaciones de entrada.
- Implementar pruebas automatizadas de integración.

## 11. Conclusión

Las siete pruebas funcionales manuales produjeron
los resultados esperados para el alcance actual.

Se confirma el funcionamiento del endpoint GET de
habitaciones y el comportamiento del enrutamiento
ante rutas inexistentes y métodos no permitidos.

El porcentaje de aprobación corresponde únicamente
a los casos ejecutados y no garantiza la ausencia
de defectos en todo el sistema.

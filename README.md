# Incidet API
API REST para consulta y registro de incidentes en la empresa.

Funcionalidad:
- Consultar incidentes registrados.
- Listar incidentes.
- Consultar incidente por ID.

Esta aplicación esta realizada con Docker, por lo tanto puede ejecutar con un comando.

## Tecnologías utilizadas:
- .NET 10 (ASP.NET Core Web API)
- Entity Framework Core
- SQL Server
- Docker
- Docker Compose
- Postman en uso de pruebas

## Instrucciones para ejecutar la aplicación:

1. Clonar el repositorio:
   
2. Crear archivo .env con las siguientes variables de entorno:
   ```
   DB_NAME=IncidentDB
   DB_PASSWORD=StrongPassword_2026!
   ```
3. Ejecutar el siguiente comando en la terminal para construir y ejecutar los contenedores de Docker:
   ```
   docker-compose up --build
   ```
4. La API estará disponible en:
   `http://localhost:5000` 
   y la base de datos SQL Server en:
   `localhost,1433`

## Endpoints disponibles:

### Obtener incidentes:
- `GET /api/incidents`
### Obtener incidentes por Id:
- `GET /api/incidents/{id}`: Consultar un incidente por su ID.
### Registrar incidentes:
- `POST /api/incidents`: Registrar un nuevo incidente.
 
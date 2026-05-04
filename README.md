

Frontend UI: https://lively-pebble-079bfd210.7.azurestaticapps.net

API / Swagger Documentation: https://tiny-url-services-a0gba9bgggb8dsfk.centralus-01.azurewebsites.net/swagger/index.html

Backend
.NET 6 Web API: Core service logic and routing.
Entity Framework Core: ORM for database interactions.
SQLite: Lightweight, portable database used for production and development.
Serilog: Structured logging with custom middleware to capture full Request and Response payloads.
Azure Blob Storage: Persistent storage for application logs, organized by date.

Frontend
Angular 14: Component-based web framework for the management UI.

Installation & Setup
Backend
Navigate to the backend directory.
Add your Azure Storage connection string to appsettings.json.
Run dotnet run to start the service and apply database migrations.

Frontend
Navigate to the Angular project folder.
Install dependencies: npm install.
Run ng serve to view the app at http://localhost:4200/

Logs are stored in Azure Blob Storage in the following format:
app-tinyurl-logs/{yyyy}/{MM}/{dd}/log.txt.
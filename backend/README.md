# Backend Setup

1. Create an ASP.NET Web API project in this folder:
   - Run: `dotnet new webapi -n Backend`
2. Add MongoDB C# Driver:
   - Run: `dotnet add Backend package MongoDB.Driver`
3. Implement TODO API endpoints in `Backend/Controllers/TodoController.cs`.
4. Configure MongoDB connection in `Backend/appsettings.json`.

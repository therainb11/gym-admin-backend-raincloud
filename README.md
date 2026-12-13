# Vikingos Gym: backend

API en ASP.NET Core (.NET 10), monolito modular por capas.

## Arranque
    cp .env.example .env      # cambia la contraseña
    docker compose up -d
    dotnet run --project src/GymManagement.Api
La ruta /health responde "Healthy". La API todavía no se conecta a la base.

## Pendiente
EF Core + PostgreSQL y primera migración, Identity, pruebas, Swagger.
Catálogos de información en pausa.

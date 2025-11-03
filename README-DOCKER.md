# 🐳 Security Model - Docker Setup

Este proyecto está configurado para ejecutarse completamente en Docker con migraciones automáticas.

## 📋 Requisitos

- Docker Desktop instalado
- Docker Compose

## 🚀 Inicio Rápido

### 1. Levantar todo el proyecto (SQL Server + API)

```bash
docker-compose up --build
```

**¿Qué hace esto?**
- ✅ Levanta SQL Server 2022 en el puerto `1433`
- ✅ Espera a que SQL Server esté listo (healthcheck)
- ✅ Compila y levanta la API .NET en el puerto `5000`
- ✅ **Aplica automáticamente las migraciones a la base de datos**
- ✅ Inicia la aplicación

### 2. Acceder a la aplicación

- **API:** http://localhost:5000
- **Swagger:** http://localhost:5000 (Swagger está en la raíz)
- **SQL Server:** `localhost:1433`
  - **User:** `sa`
  - **Password:** `SqlServer2025!`
  - **Database:** `SecurityModel`

### 3. Detener el proyecto

```bash
# Detener contenedores
docker-compose down

# Detener y ELIMINAR volúmenes (base de datos)
docker-compose down -v
```

## 📝 Comandos Útiles

### Ver logs en tiempo real
```bash
docker-compose logs -f api
docker-compose logs -f sqlserver
```

### Reiniciar solo la API (sin SQL Server)
```bash
docker-compose restart api
```

### Reconstruir la imagen de la API
```bash
docker-compose up --build api
```

### Conectarse a SQL Server desde la terminal
```bash
docker exec -it security-model-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P SqlServer2025! -C
```

### Ver contenedores corriendo
```bash
docker-compose ps
```

## 🗄️ Migraciones

### Migraciones Automáticas
Las migraciones se aplican **automáticamente** al iniciar la aplicación. No necesitas hacer nada.

### Crear una nueva migración (sin Docker)
Si necesitas crear una nueva migración:

```bash
cd Web
dotnet ef migrations add NombreDeMigracion --project ../Entity --startup-project .
```

Luego reinicia Docker Compose para aplicarla:
```bash
docker-compose restart api
```

## 🔧 Configuración

### Variables de Entorno (docker-compose.yml)

Puedes cambiar la configuración editando `docker-compose.yml`:

```yaml
environment:
  - ASPNETCORE_ENVIRONMENT=Development
  - ConnectionStrings__DefaultConnection=Server=sqlserver,1433;Database=SecurityModel;...
```

### Cambiar puerto de la API

En `docker-compose.yml`, cambia:
```yaml
ports:
  - "5000:8080"  # <-- Cambia 5000 por el puerto que quieras
```

## 🐛 Troubleshooting

### Error: "Cannot connect to SQL Server"
- Espera 30 segundos después de `docker-compose up`
- SQL Server tarda en iniciar por primera vez
- Verifica con: `docker-compose logs sqlserver`

### Error: "Port 1433 already in use"
- Tienes SQL Server instalado localmente
- Cambia el puerto en docker-compose.yml:
  ```yaml
  ports:
    - "1434:1433"  # Usa 1434 en lugar de 1433
  ```

### Error: "Port 5000 already in use"
- Cambia el puerto en docker-compose.yml (ver arriba)

### Resetear base de datos completamente
```bash
docker-compose down -v
docker-compose up --build
```

## 📦 Estructura Docker

```
Security.Model/
├── Dockerfile              # Build de la app .NET
├── docker-compose.yml      # Orquestación (SQL + API)
├── .dockerignore          # Archivos ignorados
└── Web/
    └── Program.cs         # ⚡ Migraciones automáticas aquí
```

## 🎯 Flujo de Inicio

1. **Docker Compose inicia SQL Server**
2. **Healthcheck espera a que SQL esté listo**
3. **Docker Compose inicia la API**
4. **Program.cs detecta migraciones pendientes**
5. **Se aplican migraciones automáticamente**
6. **API lista para usar** ✅

## 🔐 Seguridad

**⚠️ IMPORTANTE:** La contraseña de SQL Server en este archivo es para desarrollo.

**Para producción:**
- Usa variables de entorno externas
- Usa Docker Secrets
- Cambia las contraseñas por defecto

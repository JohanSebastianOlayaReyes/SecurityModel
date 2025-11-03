# 📋 Guía de Pruebas de Endpoints - Security Model API

## 📌 Información General

- **Base URL**: `http://localhost:5000`
- **Swagger UI**: `http://localhost:5000/`
- **Autenticación**: JWT Bearer Token
- **Base de Datos**: SQL Server 2022 (localhost:1434)

---

## 🔐 Endpoints de Autenticación JWT

### 1. Login (POST /api/Auth/login)

Autentica un usuario y devuelve un JWT token más un refresh token.

**Solicitud:**
```bash
curl -X POST "http://localhost:5000/api/Auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@test.com",
    "password": "admin123"
  }'
```

**Respuesta exitosa (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "UmRXsqn8IKoOh+6BlKm4FkhDnyOx...",
  "email": "admin@test.com",
  "roleName": "Admin",
  "userId": 1,
  "expiresAt": "2025-11-03T05:13:02Z",
  "refreshTokenExpiresAt": "2025-11-10T04:13:02Z"
}
```

**Datos importantes:**
- ✅ `token`: Token JWT válido por **60 minutos**
- ✅ `refreshToken`: Token de renovación válido por **7 días**
- ✅ Guarda ambos tokens para usarlos en siguientes requests

---

### 2. Validar Token (GET /api/Auth/validate)

Verifica si un token JWT es válido y retorna información del usuario.

**Solicitud:**
```bash
TOKEN="eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."

curl "http://localhost:5000/api/Auth/validate" \
  -H "Authorization: Bearer $TOKEN"
```

**Respuesta exitosa (200 OK):**
```json
{
  "valid": true,
  "userId": "1",
  "email": "admin@test.com",
  "role": "Admin"
}
```

**Respuesta con token inválido (401 Unauthorized):**
```json
{
  "message": "Token inválido o expirado"
}
```

---

### 3. Renovar Token (POST /api/Auth/refresh)

Renueva un JWT token expirado usando el refresh token.

**Solicitud:**
```bash
curl -X POST "http://localhost:5000/api/Auth/refresh" \
  -H "Content-Type: application/json" \
  -d '{
    "token": "TOKEN_EXPIRADO_AQUI",
    "refreshToken": "UmRXsqn8IKoOh+6BlKm4FkhDnyOx..."
  }'
```

**Respuesta exitosa (200 OK):**
```json
{
  "token": "NUEVO_TOKEN...",
  "refreshToken": "NUEVO_REFRESH_TOKEN...",
  "email": "admin@test.com",
  "roleName": "Admin",
  "userId": 1,
  "expiresAt": "2025-11-03T06:05:30Z",
  "refreshTokenExpiresAt": "2025-11-10T05:05:30Z"
}
```

**Notas:**
- ⚠️ El refresh token viejo queda marcado como "usado" y no puede reutilizarse
- ✅ Se genera un nuevo par de tokens (JWT + RefreshToken)

---

### 4. Logout (POST /api/Auth/logout)

Cierra sesión revocando el refresh token específico.

**Solicitud:**
```bash
TOKEN="eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."

curl -X POST "http://localhost:5000/api/Auth/logout" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "token": "'"$TOKEN"'",
    "refreshToken": "UmRXsqn8IKoOh+6BlKm4FkhDnyOx..."
  }'
```

**Respuesta exitosa (200 OK):**
```json
{
  "message": "Sesión cerrada exitosamente"
}
```

**Nota importante:**
- ⚠️ El JWT token sigue siendo válido hasta que expire (no se puede revocar)
- ✅ El refresh token queda revocado y no puede usarse para renovar

---

### 5. Logout Global (POST /api/Auth/logout-all)

Cierra TODAS las sesiones del usuario revocando todos sus refresh tokens.

**Solicitud:**
```bash
TOKEN="eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."

curl -X POST "http://localhost:5000/api/Auth/logout-all" \
  -H "Authorization: Bearer $TOKEN"
```

**Respuesta exitosa (200 OK):**
```json
{
  "message": "Todas las sesiones han sido cerradas exitosamente"
}
```

---

## 📦 Endpoints CRUD (Protegidos con JWT)

Todos los siguientes endpoints requieren autenticación JWT. Agrega el header:
```
Authorization: Bearer {TU_TOKEN_AQUI}
```

### Estructura General de Endpoints CRUD

Cada entidad tiene los siguientes endpoints:

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/{Entity}` | Obtener todas las entidades activas |
| GET | `/api/{Entity}/{id}` | Obtener una entidad por ID |
| POST | `/api/{Entity}` | Crear nueva entidad |
| PUT | `/api/{Entity}/{id}` | Actualizar entidad completa |
| PATCH | `/api/{Entity}/{id}` | Actualizar parcialmente |
| DELETE | `/api/{Entity}/logic/{id}` | Eliminación lógica (soft delete) |
| DELETE | `/api/{Entity}/permanent/{id}` | Eliminación permanente |

**Entidades disponibles:** `Rol`, `Person`, `User`, `Form`, `Module`, `Permission`, `FormModule`, `RolFormPermission`, `UserRol`

---

## 🧪 Ejemplos de Pruebas CRUD

### Crear un Rol (POST /api/Rol)

**Solicitud:**
```bash
curl -X POST "http://localhost:5000/api/Rol" \
  -H "Content-Type: application/json" \
  -d '{
    "typeRol": "Admin",
    "description": "Rol de administrador"
  }'
```

**Respuesta exitosa (201 Created):**
```json
{
  "typeRol": "Admin",
  "description": "Rol de administrador",
  "id": 1,
  "active": true,
  "createAt": "2025-11-03T04:04:02.19Z",
  "updateAt": "2025-11-03T04:04:02.19Z",
  "deleteAt": null
}
```

---

### Crear una Persona (POST /api/Person)

**Solicitud:**
```bash
curl -X POST "http://localhost:5000/api/Person" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Juan",
    "secondName": "Carlos",
    "firstLastName": "Perez",
    "secondLastName": "Gomez",
    "document": "123456789",
    "phone": "3001234567"
  }'
```

**Respuesta exitosa (201 Created):**
```json
{
  "firstName": "Juan",
  "secondName": "Carlos",
  "firstLastName": "Perez",
  "secondLastName": "Gomez",
  "phoneNumber": 0,
  "numberIdentification": 0,
  "id": 1,
  "active": true,
  "createAt": "2025-11-03T04:04:18.82Z",
  "updateAt": "2025-11-03T04:04:18.82Z",
  "deleteAt": null
}
```

---

### Crear un Usuario (POST /api/User)

**Solicitud:**
```bash
curl -X POST "http://localhost:5000/api/User" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@test.com",
    "password": "admin123",
    "rolId": 1,
    "personId": 1
  }'
```

**Respuesta exitosa (201 Created):**
```json
{
  "email": "admin@test.com",
  "password": "admin123",
  "rolId": 1,
  "personId": 1,
  "id": 1,
  "active": true,
  "createAt": "2025-11-03T04:04:25.80Z",
  "updateAt": "2025-11-03T04:04:25.80Z",
  "deleteAt": null
}
```

---

### Listar Usuarios (GET /api/User)

**Solicitud:**
```bash
TOKEN="eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."

curl "http://localhost:5000/api/User" \
  -H "Authorization: Bearer $TOKEN"
```

**Respuesta exitosa (200 OK):**
```json
[
  {
    "email": "admin@test.com",
    "password": "admin123",
    "rolId": 1,
    "personId": 1,
    "id": 1,
    "active": true,
    "createAt": "2025-11-03T04:04:25.80Z",
    "updateAt": "2025-11-03T04:04:25.80Z",
    "deleteAt": null
  }
]
```

---

### Obtener Usuario por ID (GET /api/User/{id})

**Solicitud:**
```bash
TOKEN="eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."

curl "http://localhost:5000/api/User/1" \
  -H "Authorization: Bearer $TOKEN"
```

**Respuesta exitosa (200 OK):**
```json
{
  "email": "admin@test.com",
  "password": "admin123",
  "rolId": 1,
  "personId": 1,
  "id": 1,
  "active": true,
  "createAt": "2025-11-03T04:04:25.80Z",
  "updateAt": "2025-11-03T04:04:25.80Z",
  "deleteAt": null
}
```

**Respuesta si no existe (404 Not Found):**
```json
{
  "message": "No se encontró User con Id 999"
}
```

---

### Actualizar Usuario Completo (PUT /api/User/{id})

**Solicitud:**
```bash
TOKEN="eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."

curl -X PUT "http://localhost:5000/api/User/1" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@test.com",
    "password": "newpassword123",
    "rolId": 1,
    "personId": 1
  }'
```

**Respuesta exitosa (204 No Content):**
Sin contenido en el body

---

### Actualizar Parcialmente (PATCH /api/User/{id})

**Solicitud:**
```bash
TOKEN="eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."

curl -X PATCH "http://localhost:5000/api/User/1" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "password": "updatedpassword"
  }'
```

**Respuesta exitosa (204 No Content):**
Sin contenido en el body

**Nota:** Solo actualiza los campos enviados, el resto queda igual.

---

### Eliminación Lógica (DELETE /api/User/logic/{id})

**Solicitud:**
```bash
TOKEN="eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."

curl -X DELETE "http://localhost:5000/api/User/logic/1" \
  -H "Authorization: Bearer $TOKEN"
```

**Respuesta exitosa (204 No Content):**
Sin contenido en el body

**Nota:** El registro se marca como eliminado (deleteAt = fecha actual, active = false) pero NO se borra de la BD.

---

### Eliminación Permanente (DELETE /api/User/permanent/{id})

**Solicitud:**
```bash
TOKEN="eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."

curl -X DELETE "http://localhost:5000/api/User/permanent/1" \
  -H "Authorization: Bearer $TOKEN"
```

**Respuesta exitosa (204 No Content):**
Sin contenido en el body

**⚠️ ADVERTENCIA:** Esta operación es IRREVERSIBLE. El registro se elimina permanentemente de la base de datos.

---

## 🎯 Flujo Completo de Prueba (Paso a Paso)

### 1. Preparar Datos de Prueba

```bash
# 1. Crear Rol
curl -X POST "http://localhost:5000/api/Rol" \
  -H "Content-Type: application/json" \
  -d '{"typeRol": "Admin", "description": "Administrador del sistema"}'

# 2. Crear Persona
curl -X POST "http://localhost:5000/api/Person" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Juan",
    "firstLastName": "Perez",
    "document": "123456789",
    "phone": "3001234567"
  }'

# 3. Crear Usuario
curl -X POST "http://localhost:5000/api/User" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@test.com",
    "password": "admin123",
    "rolId": 1,
    "personId": 1
  }'
```

---

### 2. Autenticarse

```bash
# Login
curl -X POST "http://localhost:5000/api/Auth/login" \
  -H "Content-Type: application/json" \
  -d '{"email": "admin@test.com", "password": "admin123"}' \
  | tee /tmp/login_response.json

# Extraer el token (en Linux/Mac/WSL)
TOKEN=$(cat /tmp/login_response.json | grep -o '"token":"[^"]*"' | cut -d'"' -f4)
echo "Token: $TOKEN"
```

---

### 3. Usar Endpoints Protegidos

```bash
# Listar usuarios (requiere token)
curl "http://localhost:5000/api/User" \
  -H "Authorization: Bearer $TOKEN"

# Validar token
curl "http://localhost:5000/api/Auth/validate" \
  -H "Authorization: Bearer $TOKEN"
```

---

### 4. Renovar Token (cuando expire)

```bash
# Extraer refresh token del login anterior
REFRESH_TOKEN=$(cat /tmp/login_response.json | grep -o '"refreshToken":"[^"]*"' | cut -d'"' -f4)

# Renovar token
curl -X POST "http://localhost:5000/api/Auth/refresh" \
  -H "Content-Type: application/json" \
  -d "{\"token\": \"$TOKEN\", \"refreshToken\": \"$REFRESH_TOKEN\"}"
```

---

### 5. Cerrar Sesión

```bash
# Logout individual
curl -X POST "http://localhost:5000/api/Auth/logout" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d "{\"token\": \"$TOKEN\", \"refreshToken\": \"$REFRESH_TOKEN\"}"

# Logout global (cierra todas las sesiones)
curl -X POST "http://localhost:5000/api/Auth/logout-all" \
  -H "Authorization: Bearer $TOKEN"
```

---

## 🔍 Códigos de Respuesta HTTP

| Código | Significado | Cuándo ocurre |
|--------|-------------|---------------|
| 200 OK | Éxito | GET, POST login, validación |
| 201 Created | Recurso creado | POST (crear entidad) |
| 204 No Content | Éxito sin contenido | PUT, PATCH, DELETE |
| 400 Bad Request | Datos inválidos | Validación fallida |
| 401 Unauthorized | No autenticado | Token inválido/expirado |
| 404 Not Found | No encontrado | GET/PUT/DELETE con ID inexistente |
| 500 Internal Server Error | Error del servidor | Excepción no controlada |

---

## 📝 Notas Importantes

### Seguridad
⚠️ **IMPORTANTE**: Este proyecto está en **desarrollo**. Para producción:
- Implementar hashing de contraseñas (BCrypt/Argon2)
- Usar HTTPS en producción
- Cambiar `SecretKey` de JWT por una clave segura
- Implementar rate limiting
- Validar y sanitizar todas las entradas

### Headers Requeridos
```
Content-Type: application/json       # Para POST/PUT/PATCH
Authorization: Bearer {token}         # Para endpoints protegidos
```

### Formato de Fechas
Todas las fechas se retornan en formato ISO 8601 UTC:
```
2025-11-03T04:04:25.8048129Z
```

### Soft Delete
- Los registros eliminados lógicamente NO aparecen en GET (se filtran automáticamente)
- Se pueden recuperar modificando `deleteAt = null` y `active = true`

---

## 🐛 Troubleshooting

### Error: "No route matches the supplied values"
**Solución**: Se arregló cambiando `CreatedAtAction` por `StatusCode(201, result)` en BaseController

### Error: "Token inválido" en logout
**Solución**: Se arregló agregando múltiples formas de extraer el claim "sub" del token

### Error: "Port already in use"
**Solución**:
- API usa puerto 5000
- SQL Server usa puerto 1434 (cambiado de 1433 por conflicto)

### Token expirado
**Solución**: Usa el endpoint `/api/Auth/refresh` con tu refresh token

---

## 📚 Recursos Adicionales

- **Swagger UI**: http://localhost:5000
- **Docker Commands**: Ver `README-DOCKER.md`
- **SQL Server**: `localhost,1434` (sa / SqlServer2025!)
- **Logs**: `docker-compose logs -f api`

---

**Última actualización**: 2025-11-03
**Versión API**: v1
**Framework**: .NET 9.0

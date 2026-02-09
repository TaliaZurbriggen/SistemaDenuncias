# Sistema de Gestión de Denuncias – Backend

API REST desarrollada en **ASP.NET Core** para la gestión integral de denuncias judiciales.
El sistema permite registrar denuncias, administrar estados, mantener historial, agregar observaciones y acceder a métricas, con control de acceso por roles.

Este proyecto fue desarrollado con fines académicos y de portfolio, siguiendo buenas prácticas de arquitectura y seguridad.

---

## 🛠 Tecnologías utilizadas

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT (JSON Web Tokens)
- Swagger / OpenAPI

---

## 🏗 Arquitectura

- Controllers: Exponen los endpoints HTTP
- Services: Contienen la lógica de negocio
- DTOs: Modelos de transferencia de datos
- Entities: Modelos de dominio
- Data: DbContext y configuración de EF Core

Arquitectura orientada a servicios, desacoplada y escalable.

---

## 🔐 Autenticación y Autorización

El sistema utiliza **JWT** para la autenticación.

### Roles soportados:
- **Operador Judicial**
- **Supervisor**

El acceso a los endpoints está segmentado según el rol del usuario.

---

## 📋 Funcionalidades principales

- Login con JWT
- Endpoint `/auth/me` para obtener datos del usuario autenticado
- Registro de denuncias
- Asociación de denuncias a:
  - Ciudadano
  - Tipo de denuncia
  - Estado
- Gestión automática del historial de estados
- Agregado y consulta de observaciones
- Consulta de denuncias con filtros
- Métricas generales para supervisores
- Gestión de ciudadanos mediante DNI (búsqueda y validación)

---

## 📊 Endpoints principales

### Autenticación
- `POST /auth/login`
- `GET /auth/me`

### Denuncias
- `POST /denuncias`
- `GET /denuncias`
- `GET /denuncias/{id}`
- `PUT /denuncias/{id}/estado`

### Historial y observaciones
- `GET /denuncias/{id}/historial`
- `POST /denuncias/{id}/observaciones`
- `GET /denuncias/{id}/observaciones`

### Dashboard (Supervisor)
- `GET /dashboard/metricas`

---

## 👤 Gestión de ciudadanos

- Los ciudadanos se identifican mediante **DNI (int)**.
- Al crear una denuncia:
  - Se busca el ciudadano por DNI.
  - Si no existe, se solicita previamente la creación del ciudadano con todos sus datos.
- Esto asegura integridad y consistencia de la información.

---

## ▶️ Ejecución del proyecto

1. Clonar el repositorio
2. Configurar la cadena de conexión en `appsettings.json`
3. Ejecutar las migraciones:
   ```bash
   Add-Migration InitialCreate
   Update-Database

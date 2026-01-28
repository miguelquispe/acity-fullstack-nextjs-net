
# Acity Fullstack Next.js & .NET

## Estructura del Proyecto

- **GestionPedidos**: Backend .NET 8 (API REST, JWT)
- **pedidos-web**: Frontend Next.js 16 (App Router, Tailwind CSS)

---

## Comandos de Ejecución


### Backend (.NET)

Puedes abrir la solución `GestionPedidos.sln` directamente con **Visual Studio 2022** para desarrollo, depuración y administración de la base de datos.


```bash
cd GestionPedidos/GestionPedidos.Api
# Restaurar paquetes
dotnet restore
# Ejecutar migraciones
dotnet ef database update
# Ejecutar API
dotnet run
```

Por defecto, la API corre en https://localhost:7095

El backend incluye un **seeder** que crea usuarios de prueba automáticamente al iniciar la aplicación por primera vez. Puedes modificar los datos iniciales en el archivo correspondiente dentro de `Infrastructure/Persistence/DbInitializer.cs`.


### Usuarios de prueba
```

email = "mq@acity.com
pass = "admin123"

Email = "user@acity.com
pass = "user123"
        
```

### Frontend (Next.js)

```bash
cd pedidos-web
# Instalar dependencias
npm install
# Ejecutar en desarrollo
npm run dev
```

Por defecto, la app corre en http://localhost:3000

### Rutas

```
login: http://localhost:3000/login
pedidos: http://localhost:3000/pedidos
        
```

---

## Consideraciones de Autenticación y Seguridad

- El backend retorna el JWT en el body tras login.
- El frontend almacena el token en **localStorage** por simplicidad, ya que los API routes de Next.js no pueden acceder a localStorage ni a cookies httpOnly desde el servidor.
- Todas las llamadas autenticadas al backend se hacen desde el cliente, enviando el token en el header personalizado `x-access-token`.
- **Importante:** Usar localStorage para JWT no es seguro en producción (riesgo de XSS). Para un entorno real, se recomienda almacenar el token en una cookie httpOnly y proteger rutas con middleware.
- La navegación segura se implementa en el cliente: si no hay token, se redirige automáticamente al login antes de cargar datos protegidos.

---


## Mejoras Futuras

- Migrar el almacenamiento del token a cookies httpOnly.
- Proteger rutas sensibles usando middleware de Next.js.
- Implementar logout seguro y expiración de sesión.
- Integrar **FluentValidation** para validación robusta en el backend.
- Usar **MediatR** para desacoplar la lógica de negocio y mejorar la mantenibilidad.
- Aplicar más buenas prácticas de Clean Architecture y DDD.
- Mejorar la cobertura de tests y CI/CD.
+- Integrar un **mapper** (por ejemplo, AutoMapper) para transformar entidades y DTOs de forma eficiente.
- Implementar un flujo de **reset token** para JWT con revocación segura de tokens.


---

##  Stack

- Next.js 16 (App Router, RSC)
- .NET 8 (Minimal APIs, Clean Architecture)
- Tailwind CSS

---
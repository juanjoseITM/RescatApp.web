# RescatApp.Web

Frontend de **RescatApp** hecho en **ASP.NET Core MVC (Razor)**. No tiene base de datos propia: todo lo consulta y guarda llamando a la API de RescatApp (repositorio separado).

## Cómo se conecta con el backend

```
Navegador → Controlador MVC → ApiService (HttpClient) → API RescatApp → SQL Server
```

- `Services/ApiService.cs`: único punto de contacto con la API. Hace GET, POST, PUT, PATCH y DELETE, envía el token JWT de la sesión y traduce los errores de la API (`{ "mensaje": ... }`) a mensajes en pantalla.
- `Controllers/`: un controlador por módulo; reciben el formulario, llaman a `ApiService` y devuelven la vista.
- `Models/`: las mismas clases que devuelve la API (Usuario, Mascota, Refugio, Seguimiento, Solicitud).
- `Filters/SesionRequeridaAttribute.cs`: si no hay sesión, redirige al login.
- La URL de la API está en `appsettings.json` → `Api:BaseUrl`.

## Pantallas

| Módulo | Qué hace | Endpoints que usa |
|---|---|---|
| Cuenta | Login, registro y salir | `POST api/Usuarios/login`, `POST api/Usuarios` |
| Usuarios | Listar, crear, editar, eliminar | `GET/POST/PUT/DELETE api/Usuarios` |
| Mascotas | Listar con filtros, registrar, editar, eliminar | `GET/POST/PUT/DELETE api/Mascotas` |
| Seguimientos | Ver y registrar seguimientos de una mascota | `GET api/Seguimientos/mascota/{id}`, `POST api/Seguimientos` |
| Solicitudes | Ver todas o las mías, crear, cambiar estado | `GET/POST api/SolicitudesAdopcion`, `PATCH .../{id}/estado` |
| Refugios | Listar y registrar | `GET/POST api/Refugios` |

## Cómo correrlo

1. Levantar la API de RescatApp (por defecto escucha en `http://localhost:5174`).
2. Si la API está en otra dirección, cambiar `Api:BaseUrl` en `appsettings.json`.
3. Correr este proyecto (`dotnet run` o F5 en Visual Studio) y abrir la URL que muestra la consola.

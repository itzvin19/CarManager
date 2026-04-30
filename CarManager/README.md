# 🚗 API REST - Gestión de Autos

API REST desarrollada en **.NET 6/7/8** para la gestión de autos (CRUD), permitiendo crear, listar, actualizar y eliminar registros.

---

## 📌 Tecnologías utilizadas

* .NET 6 / 7 / 8
* Entity Framework Core
* Base de datos: PostgreSQL
* Swagger (documentación de API)

---

## ⚙️ Requisitos previos

Antes de ejecutar el proyecto, asegúrate de tener instalado:

* [.NET SDK 6 o superior](https://dotnet.microsoft.com/download)
* Motor de base de datos:

  * PostgreSQL

---

## 🗄️ Configuración de la base de datos

1. Crear la base de datos manualmente o ejecutar el script incluido:

```
/database/script.sql
```

2. Configurar la cadena de conexión en:

```
appsettings.json
```

Ejemplo:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=CarsDB;User Id=sa;Password=TuPassword;"
}
```

---

## ▶️ Ejecución del proyecto

1. Clonar el repositorio:

```
git clone https://github.com/itzvin19/CarManager
cd CarManager
```

2. Restaurar dependencias:

```
dotnet restore
```

3. Ejecutar la API:

```
dotnet run
```

---

## 🌐 URL de la API

La API se ejecutará por defecto en:

```
https://localhost:7053
http://localhost:7053
```

---

## 📄 Documentación (Swagger)

Una vez ejecutada la API, puedes acceder a Swagger en:

```
https://localhost:7053/swagger
```

Desde ahí podrás probar todos los endpoints.

---

## 📬 Postman Collection

Se incluye una colección de Postman en el repositorio:

```
/postman/CarsAPI.postman_collection.json
```

> Esta colección fue generada a partir de Swagger.

---

## 📦 Endpoints principales

| Método | Endpoint               | Descripción                         |
|--------|------------------------|-------------------------------------|
| GET    | /api/cars              | Listar autos                        |
| GET    | /api/cars/{id}         | Obtener auto por ID                 |
| GET    | /api/cars/dashboard    | Obtener insights de los autos       |
| GET    | /api/cars/categories   | Obtener categorías de autos         |
| POST   | /api/cars              | Crear un nuevo auto                 |
| PUT    | /api/cars/{id}         | Actualizar un auto existente        |
| DELETE | /api/cars/{id}         | Eliminar un auto                    |

---

## 🧪 Notas adicionales

* La API utiliza validaciones básicas en los modelos.
* Se recomienda usar Swagger para pruebas rápidas.
* Asegurarse de que la base de datos esté activa antes de ejecutar.

---

## 👨‍💻 Autor

Kevin Carrasco

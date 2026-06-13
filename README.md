LogiTrack fue creado originalmente como una API para la terminacion del curso Back-End Developer de Microsoft. Al finalizarlo, decidi integrarle la parte Front-end para tener un proyecto full-stack completo.
//
LogiTrack was originally created as an API for the completion of Microsoft’s Back-End Developer course. At the end, I decided to integrate the Front-end part to have a full-stack project.

Features:

-Autenticación de JWT con ASP.NET Identity y acceso basado en roles, por lo que solo los usuarios autorizados de Manager pueden modificar el inventario/pedidos.
-API de gestión de inventario y pedidos respaldadas por EF Core/SQLite con operaciones protegidas de creación/actualización/eliminación.
-Integracion de In-Memory Caching
-Frontend estatico desde wwwroot que inicia sesión, muestra inventario/pedidos y utiliza el token JWT para llamadas seguras a la API.

//

-JWT authentication with ASP.NET Identity and role-based access so only authorized Manager users can modify inventory/orders.
-Inventory and order management APIs backed by EF Core/SQLite with protected create/update/delete operations.
-Integrated In-Memory Caching
-Static frontend served from wwwroot that logs in, shows inventory/orders, and uses the JWT token for secure API calls.

ENDPOINTS:

Inventory

GET /api/inventory
Requires authentication
Returns inventory list

POST /api/inventory
Requires Manager role
Body: inventory item object
Adds a new inventory item

DELETE /api/inventory/{id}
Requires Manager role
Deletes inventory item by ID

Orders

GET /api/order
Requires authentication
Returns all orders

GET /api/order/{id}
Requires authentication
Returns one order by ID

POST /api/order
Requires Manager role
Body: order object
Creates a new order

POST /api/order/{orderId}/items/{itemId}
Requires Manager role
Adds an inventory item to an order

DELETE /api/order/{id}
Requires Manager role
Deletes an order by ID

DELETE /api/order/{orderId}/items/{itemId}
Requires Manager role
Removes an item from an order

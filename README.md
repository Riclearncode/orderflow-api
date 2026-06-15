# OrderFlow API - E-commerce Order & Inventory Management Backend

OrderFlow API is a backend API for a mini e-commerce system. It focuses on product management, shopping cart workflows, order processing, inventory tracking, payment simulation, coupon discounts, authentication, role-based authorization, caching, background jobs, and backend business rules.

The project is designed as a personal portfolio project for a Backend Developer Intern or Fresher Backend Developer role.

## Project Overview

OrderFlow API supports a basic e-commerce flow where customers can browse products, add items to their cart, create orders, apply coupons, and simulate payments. Admin and staff users can manage products, inventory, orders, and operational data depending on their role.

The system includes stock validation, transactional order creation, JWT authentication, refresh tokens, role-based authorization, unified API responses, validation handling, Redis cache for product APIs, Hangfire background jobs, and dashboard statistics for admin users.

## Tech Stack

| Technology | Usage |
| --- | --- |
| ASP.NET Core Web API | RESTful API endpoints |
| Entity Framework Core | ORM and database mapping |
| SQL Server | Main relational database |
| JWT Authentication | Access token authentication |
| Refresh Token | Token renewal with database storage and rotation |
| Role-based Authorization | Admin, Staff, and Customer access control |
| FluentValidation | Request validation |
| Redis | Product API caching |
| Hangfire | Background jobs and dashboard |
| Swagger/OpenAPI | API documentation and testing |
| Docker Compose | API, SQL Server, and Redis containers |
| xUnit | Automated tests |
| BCrypt | Password hashing |

## Architecture

The solution follows a layered architecture:

| Layer | Responsibility |
| --- | --- |
| OrderFlow.API | Handles HTTP requests, controllers, middleware, authentication pipeline, Swagger, and API response formatting. |
| OrderFlow.Application | Contains DTOs, validators, application services, business use cases, and interface contracts. |
| OrderFlow.Domain | Contains entities, enums, value objects, and core domain rules without infrastructure dependencies. |
| OrderFlow.Infrastructure | Contains EF Core DbContext, repositories, SQL Server persistence, Redis cache, JWT services, password hashing, and Hangfire integration. |
| OrderFlow.Tests | Contains automated tests for domain rules, application services, and persistence behavior. |

## Main Features

### Authentication and Authorization

- Customer registration and login.
- JWT access tokens with refresh token rotation.
- Refresh tokens are stored in the database as hashes.
- Role-based authorization for Admin, Staff, and Customer.
- Current user profile endpoint.

### Admin User Management

- Admin can view, create, update, lock or unlock, change roles, and soft-delete users.
- Admin cannot lock or delete their own account.
- Password hashes are never returned in API responses.

### Category Management

- Admin can create, update, view, and soft-delete categories.
- Category deletion is blocked when active products still belong to the category.

### Product Management

- Anonymous users and customers can view products.
- Admin and Staff can create, update, and delete products.
- Product list supports search, category filter, price filter, sorting, and pagination.
- Product cache is stored in Redis and cleared when product data changes.

### Inventory Management

- Admin and Staff can increase or adjust stock.
- Inventory changes are stored in `InventoryTransaction`.
- Stock cannot become negative.
- The user who performs the inventory action is stored when available from JWT claims.

### Cart Management

- Customers have their own cart.
- Customers can view, add, update, remove, and clear cart items.
- Cart quantity cannot exceed current product stock.
- Cart totals are calculated from current product prices.

### Order Management

- Customers can create orders from their cart.
- Order creation validates product status and stock.
- Order creation runs inside a database transaction.
- Product stock is reduced only after order creation succeeds.
- Cart items are cleared after successful order creation.
- Customers can view only their own orders.
- Admin and Staff can view all orders and update order status.

### Payment Simulation

- Customers can simulate payment for their own pending orders.
- Payment result can be `success` or `failed`.
- Successful payment changes the order status to `Paid`.
- Payment and order updates are handled in a transaction.

### Coupon and Discount

- Admin can manage coupons.
- Customers can validate and apply coupons when creating orders.
- Coupons support percent and fixed amount discounts.
- Coupons must be active, within date range, under usage limit, and meet minimum order amount.

### Background Jobs

- A notification job is queued when an order is created.
- Notification logs are stored in `NotificationLog`.
- Pending orders can be automatically cancelled after a configured expiration time.
- Auto-cancelled orders restore product stock.

### Dashboard and Statistics

- Admin can view summary statistics.
- Includes order count, revenue, orders by status, top-selling products, revenue by day, customer count, active product count, and low-stock product count.

### API Response and Validation

- API responses use a unified response format.
- Validation errors include clear field-level messages.
- Global exception handling prevents stack traces from being exposed in production responses.

### Testing

- xUnit tests cover important domain and application rules.
- Tests do not depend on the real SQL Server database.

## Key Business Rules

- Users can only access their own cart and customer order history.
- Admin-only endpoints are protected from Staff, Customer, and Anonymous users.
- Admin cannot lock or delete their own account.
- Password hashes and refresh token hashes are not returned by API endpoints.
- Customers cannot add inactive products to the cart.
- Customers cannot order products with insufficient stock.
- Order creation uses a database transaction to keep order, stock, coupon usage, and cart updates consistent.
- If order creation fails, database changes are rolled back.
- Product stock is reduced only after order creation succeeds.
- Order items store product name, SKU, unit price, quantity, and total price at the time of ordering.
- Order status must follow a valid transition flow.
- Customers can cancel only pending orders.
- Coupons must be active, valid within the date range, within usage limit, and meet the minimum order amount.
- Pending orders can be automatically cancelled after the configured expiration time, and stock is restored.

## Database Overview

| Entity | Purpose |
| --- | --- |
| User | Stores user identity, role, password hash, active status, and login metadata. |
| RefreshToken | Stores hashed refresh tokens, expiration date, revoke date, and token replacement metadata. |
| Category | Groups products into categories. |
| Product | Stores product information, price, SKU, stock quantity, category, and active status. |
| InventoryTransaction | Tracks stock changes such as imports, adjustments, sales, and cancellation restocks. |
| Cart | Represents a customer's shopping cart. |
| CartItem | Stores products and quantities inside a cart. |
| Order | Stores order header, user, status, totals, coupon, and shipping address. |
| OrderItem | Stores product snapshot data for each order line. |
| Payment | Stores simulated payment attempts and payment status. |
| Coupon | Stores discount code, discount type, value, usage limit, and validity period. |
| NotificationLog | Stores simulated notification logs created by background jobs. |

## API Documentation

Swagger UI is enabled in the Development environment.

Local URLs from the current launch profile:

```text
https://localhost:7012/swagger
http://localhost:5260/swagger
```

Docker Compose URL:

```text
http://localhost:8080/swagger
```

To test protected endpoints in Swagger:

1. Login with one of the demo accounts using `POST /api/auth/login`.
2. Copy the `accessToken` from the response.
3. Click the `Authorize` button in Swagger.
4. Enter the token in this format:

```text
Bearer {accessToken}
```

5. Use endpoints that match the role of the logged-in account.

## Demo Accounts

| Role | Email | Password |
| --- | --- | --- |
| Admin | admin@orderflow.local | Admin@123 |
| Staff | staff@orderflow.local | Staff@123 |
| Customer | customer@orderflow.local | Customer@123 |

## How to Run Locally

### Prerequisites

- .NET SDK compatible with `net10.0`
- SQL Server
- Redis

Update the connection strings in `src/OrderFlow.API/appsettings.json` if your local SQL Server or Redis settings are different.

Install EF Core CLI if it is not available:

```bash
dotnet tool install --global dotnet-ef
```

Run the project from the repository root:

```bash
dotnet restore
dotnet build
dotnet ef database update --project src/OrderFlow.Infrastructure/OrderFlow.Infrastructure.csproj --startup-project src/OrderFlow.API/OrderFlow.API.csproj
dotnet run --project src/OrderFlow.API/OrderFlow.API.csproj
```

After the API starts, open Swagger:

```text
https://localhost:7012/swagger
```

or:

```text
http://localhost:5260/swagger
```

## How to Run with Docker

The project includes Docker Compose for:

- `orderflow-api`
- `sqlserver`
- `redis`

### Docker Prerequisite

Docker commands require Docker Desktop or Docker Engine to be installed and available in your terminal `PATH`.

Check Docker before running the project:

```bash
docker --version
docker compose version
docker info
```

If the terminal returns `docker: The term 'docker' is not recognized`, Docker is not installed or is not available in `PATH`. Install Docker Desktop, restart your terminal, and run the commands again. On Windows, you can install it with:

```powershell
winget install Docker.DockerDesktop
```

If `docker --version` works but `docker info` or `docker compose up` returns an error about `docker_engine` or `failed to connect to the docker API`, Docker Desktop is installed but the Docker Engine is not running. Start Docker Desktop first, wait until it shows that Docker is running, then retry the commands.

On Windows, you can also try:

```powershell
Start-Process "C:\Program Files\Docker\Docker\Docker Desktop.exe"
```

Then verify:

```powershell
docker info
```

If Docker Desktop shows `Virtualization support not detected`, hardware virtualization is disabled or not available to Windows. Enable Intel VT-x, Intel Virtualization Technology, AMD-V, or SVM Mode in BIOS/UEFI, then enable the required Windows virtualization features:

```powershell
dism.exe /online /enable-feature /featurename:Microsoft-Windows-Subsystem-Linux /all /norestart
dism.exe /online /enable-feature /featurename:VirtualMachinePlatform /all /norestart
bcdedit /set hypervisorlaunchtype auto
wsl --update
```

Restart Windows after changing BIOS or Windows features, then open Docker Desktop again.

If Docker is not available on your machine, use the local run instructions above with your own SQL Server and Redis instances.

Run the full stack:

```bash
docker compose up -d
```

View logs:

```bash
docker compose logs -f
```

Stop and remove containers:

```bash
docker compose down
```

Swagger will be available at:

```text
http://localhost:8080/swagger
```

The API container is configured to apply EF Core migrations on startup through `Database__ApplyMigrationsOnStartup=true`.

## Testing

Run tests from the repository root:

```bash
dotnet test
```

Current tests cover domain rules, order processing, payment behavior, and DbContext configuration.

## Important API Endpoints

| Method | Endpoint | Description | Auth |
| --- | --- | --- | --- |
| POST | `/api/auth/register` | Register a customer account | Anonymous |
| POST | `/api/auth/login` | Login and receive access and refresh tokens | Anonymous |
| POST | `/api/auth/refresh-token` | Rotate refresh token and receive a new token pair | Anonymous |
| POST | `/api/auth/revoke-token` | Revoke a refresh token | Anonymous |
| GET | `/api/auth/me` | Get current user profile | Authenticated |
| GET | `/api/admin/users` | List users with search and pagination | Admin |
| POST | `/api/admin/users` | Create a user | Admin |
| PUT | `/api/admin/users/{id}` | Update user information | Admin |
| PUT | `/api/admin/users/{id}/role` | Change user role | Admin |
| PUT | `/api/admin/users/{id}/status` | Lock or unlock user | Admin |
| DELETE | `/api/admin/users/{id}` | Soft-delete user | Admin |
| GET | `/api/categories` | List categories | Admin |
| POST | `/api/categories` | Create category | Admin |
| PUT | `/api/categories/{id}` | Update category | Admin |
| DELETE | `/api/categories/{id}` | Soft-delete category | Admin |
| GET | `/api/products` | List products with search, filter, sort, and pagination | Anonymous |
| GET | `/api/products/{id}` | Get product detail | Anonymous |
| POST | `/api/products` | Create product | Admin, Staff |
| PUT | `/api/products/{id}` | Update product | Admin, Staff |
| DELETE | `/api/products/{id}` | Soft-delete product | Admin, Staff |
| POST | `/api/inventory/products/{productId}/increase` | Increase product stock | Admin, Staff |
| POST | `/api/inventory/products/{productId}/adjust` | Adjust product stock | Admin, Staff |
| GET | `/api/inventory/products/{productId}/transactions` | View product inventory history | Admin, Staff |
| GET | `/api/cart` | Get current customer's cart | Customer |
| POST | `/api/cart/items` | Add item to cart | Customer |
| PUT | `/api/cart/items/{productId}` | Update cart item quantity | Customer |
| DELETE | `/api/cart/items/{productId}` | Remove item from cart | Customer |
| DELETE | `/api/cart/clear` | Clear cart | Customer |
| POST | `/api/orders` | Create order from cart | Customer |
| GET | `/api/orders/my` | Get current customer's orders | Customer |
| GET | `/api/orders` | List all orders | Admin, Staff |
| PUT | `/api/orders/{id}/status` | Update order status | Admin, Staff |
| PUT | `/api/orders/{id}/cancel` | Cancel customer's pending order | Customer |
| POST | `/api/payments/orders/{orderId}/simulate` | Simulate payment for an order | Customer |
| GET | `/api/payments/orders/{orderId}` | Get payment history for an order | Authenticated with access rules |
| GET | `/api/payments` | List payments | Admin, Staff |
| GET | `/api/coupons` | List coupons | Admin |
| POST | `/api/coupons` | Create coupon | Admin |
| PUT | `/api/coupons/{id}` | Update coupon | Admin |
| DELETE | `/api/coupons/{id}` | Soft-delete coupon | Admin |
| POST | `/api/coupons/validate` | Validate coupon for an order amount | Customer |
| GET | `/api/dashboard/summary` | Get dashboard summary | Admin |
| GET | `/api/dashboard/orders-by-status` | Get order count by status | Admin |
| GET | `/api/dashboard/top-selling-products` | Get top-selling products | Admin |
| GET | `/api/dashboard/revenue-by-day` | Get revenue by day | Admin |
| GET | `/api/health` | Health check | Anonymous |

## Project Structure

```text
OrderFlow/
|-- src/
|   |-- OrderFlow.API/
|   |-- OrderFlow.Application/
|   |-- OrderFlow.Domain/
|   `-- OrderFlow.Infrastructure/
|-- tests/
|   `-- OrderFlow.Tests/
|-- Dockerfile
|-- docker-compose.yml
`-- OrderFlow.sln
```

## What I Learned

While building this project, I practiced designing RESTful APIs with ASP.NET Core, separating responsibilities using layered architecture, implementing JWT authentication with role-based authorization, handling transactional order creation, validating inventory rules, using EF Core migrations, integrating Redis caching, scheduling background jobs with Hangfire, and writing automated tests for important business logic.

## CV Highlights

- Built a RESTful e-commerce backend using ASP.NET Core Web API, EF Core, and SQL Server.
- Implemented JWT authentication, refresh token rotation, and role-based authorization for Admin, Staff, and Customer users.
- Developed transactional order processing with inventory validation, coupon application, stock deduction, and rollback handling.
- Added product search, filtering, sorting, pagination, Redis caching, and unified API responses.
- Integrated Hangfire background jobs for order notifications and automatic pending order cancellation.
- Wrote xUnit tests for domain rules, order workflows, payment behavior, and persistence configuration.

## Planned Features

- Real payment provider integration.
- Real email notification delivery.
- More integration tests for API endpoints.
- CI/CD pipeline.
- Cloud deployment.

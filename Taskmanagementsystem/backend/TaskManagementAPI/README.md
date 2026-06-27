# Task Management API

ASP.NET Core 8 Web API | SQL Server | EF Core | JWT Auth

## Setup in 5 Steps

### 1. Restore packages
```bash
dotnet restore
```

### 2. Update connection string
Edit `appsettings.json` → `ConnectionStrings:DefaultConnection`  
Change `Server=localhost` to your SQL Server instance if needed.

### 3. Run migrations
```bash
dotnet ef migrations add Init
dotnet ef database update
```

### 4. Run the project
```bash
dotnet run
```

### 5. Open Swagger
```
https://localhost:{port}/swagger
```

---

## API Endpoints

### Auth
| Method | Endpoint | Access | Description |
|--------|----------|--------|-------------|
| POST | /api/auth/register | Public | Register user (Role: Admin/Employee) |
| POST | /api/auth/login | Public | Login & get JWT token |

### Employees (Admin only)
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/employees?page=1&pageSize=10&search= | List with search & pagination |
| GET | /api/employees/{id} | Get by ID |
| PUT | /api/employees/{id} | Update name/email |
| DELETE | /api/employees/{id} | Soft delete |

### Tasks
| Method | Endpoint | Access | Description |
|--------|----------|--------|-------------|
| GET | /api/tasks | Admin | All tasks with filters |
| GET | /api/tasks/my | Employee | Own tasks with filters |
| GET | /api/tasks/{id} | Both | Get task by ID |
| POST | /api/tasks | Admin | Create & assign task |
| PUT | /api/tasks/{id} | Admin | Update task |
| PATCH | /api/tasks/{id}/status | Employee | Update own task status |
| DELETE | /api/tasks/{id} | Admin | Soft delete task |
| GET | /api/tasks/dashboard | Admin | Dashboard summary |

### Task Filter Query Params
```
?status=Pending|InProgress|Completed
&priority=Low|Medium|High
&dueDate=2024-12-31
&sortBy=CreatedAt|DueDate
&descending=true
&page=1&pageSize=10
```

---

## Testing Flow in Swagger

1. `POST /api/auth/register` → create an Admin (Role: "Admin")
2. `POST /api/auth/register` → create an Employee (Role: "Employee")
3. `POST /api/auth/login` → get JWT token
4. Click **Authorize** in Swagger → paste token
5. `POST /api/tasks` → assign a task to the employee
6. Login as Employee → `PATCH /api/tasks/{id}/status` → update status
7. `GET /api/tasks/dashboard` → see counts

---

## Architecture

```
Controllers     → HTTP layer, auth guards, routing
Services        → Business logic
Repositories    → Data access (Generic Repository pattern)
DTOs            → Input/output contracts
Mappings        → AutoMapper profiles
Middlewares     → Global exception handling
Models          → EF Core entities
Data            → AppDbContext
```

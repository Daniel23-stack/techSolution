# TechSolutions - Secure Data Management System

A modern, full-stack enterprise application built with .NET 8 and Angular 19, featuring secure customer data management with JWT authentication, role-based authorization, and clean architecture principles.

## 🚀 Features

- **Customer Management**: Full CRUD operations with pagination and search
- **Authentication & Authorization**: JWT-based authentication with role-based access control
- **Clean Architecture**: Domain-Driven Design with clear separation of concerns
- **CQRS Pattern**: Command Query Responsibility Segregation using MediatR
- **Caching**: Redis and in-memory caching support
- **Rate Limiting**: IP-based rate limiting for API protection
- **Audit Trail**: Automatic tracking of created/updated by and timestamps
- **Validation**: FluentValidation for business rule enforcement
- **Logging**: Structured logging with Serilog
- **API Documentation**: Swagger/OpenAPI with JWT support

## 🏗️ Architecture

### Backend (.NET 8)
```
TechSolutions/
├── TechSolutions.Domain/          # Core business entities and interfaces
├── TechSolutions.Application/     # Business logic, CQRS handlers, DTOs
├── TechSolutions.Infrastructure/  # Data access, Identity, External services
└── TechSolutions.Api/            # REST API, Controllers, Middleware
```

### Frontend (Angular 19)
```
TechSolutions.Web/
└── src/app/
    ├── core/          # Guards, Interceptors, Services
    ├── features/      # Feature modules (Auth, Customers)
    ├── layout/        # Layout components
    └── shared/        # Shared models and utilities
```

## 🛠️ Technology Stack

### Backend
- **.NET 8** - Modern C# framework
- **Entity Framework Core** - ORM for database access
- **ASP.NET Identity** - User authentication and authorization
- **MediatR** - CQRS implementation
- **AutoMapper** - Object-to-object mapping
- **FluentValidation** - Input validation
- **Serilog** - Structured logging
- **SQL Server** - Primary database
- **Redis** - Distributed caching (optional)
- **Swagger** - API documentation

### Frontend
- **Angular 19** - Modern web framework with standalone components
- **TypeScript** - Type-safe JavaScript
- **RxJS** - Reactive programming
- **SCSS** - Styling

## 📋 Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js](https://nodejs.org/) (v18 or higher)
- [Angular CLI](https://angular.io/cli) (v19)
- [SQL Server](https://www.microsoft.com/sql-server) or SQL Server LocalDB
- [Redis](https://redis.io/) (optional, for distributed caching)

## 🚦 Getting Started

### 1. Clone the Repository
```bash
git clone <repository-url>
cd TechSolutions
```

### 2. Backend Setup

#### Configure Database Connection
Update the connection string in `TechSolutions.Api/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TechSolutionsDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

#### Configure JWT Settings
Update JWT settings in `TechSolutions.Api/appsettings.json`:
```json
{
  "JwtSettings": {
    "Secret": "YourSuperSecretKeyThatShouldBeAtLeast32CharactersLong!",
    "Issuer": "TechSolutions",
    "Audience": "TechSolutionsApp",
    "ExpirationInMinutes": 60,
    "RefreshTokenExpirationInDays": 7
  }
}
```

#### Apply Database Migrations
```bash
cd TechSolutions.Api
dotnet ef database update
```

#### Run the API
```bash
dotnet run
```

The API will be available at:
- **HTTPS**: `https://localhost:7xxx`
- **HTTP**: `http://localhost:5xxx`
- **Swagger**: `https://localhost:7xxx/swagger`

### 3. Frontend Setup

#### Install Dependencies
```bash
cd TechSolutions.Web
npm install
```

#### Configure API Endpoint
Update the API URL in `TechSolutions.Web/src/environments/environment.ts`:
```typescript
export const environment = {
  production: false,
  apiUrl: 'https://localhost:7xxx/api'
};
```

#### Run the Application
```bash
npm start
# or
ng serve
```

The application will be available at `http://localhost:4200`

## 👤 Default Users

After running the application, you can register new users. The system automatically seeds two roles:
- **Admin** - Full access including delete operations
- **User** - Standard CRUD operations (except delete)

## 📚 API Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login and get JWT token

### Customers (Requires Authentication)
- `GET /api/customers` - Get all customers (with pagination)
- `GET /api/customers/{id}` - Get customer by ID
- `POST /api/customers` - Create new customer
- `PUT /api/customers/{id}` - Update customer
- `DELETE /api/customers/{id}` - Delete customer (Admin only)

## 🔒 Security Features

- **JWT Authentication**: Secure token-based authentication
- **Role-Based Authorization**: Admin and User roles
- **Password Policy**: Minimum 8 characters with complexity requirements
- **Account Lockout**: Protection against brute force attacks
- **CORS**: Configured for Angular app
- **Rate Limiting**: 100 requests per minute per IP
- **HTTPS**: Enforced in production

## 🧪 Testing

### Backend Tests
```bash
cd TechSolutions.Api
dotnet test
```

### Frontend Tests
```bash
cd TechSolutions.Web
npm test
```

## 📦 Building for Production

### Backend
```bash
cd TechSolutions.Api
dotnet publish -c Release -o ./publish
```

### Frontend
```bash
cd TechSolutions.Web
ng build --configuration production
```

## 🔧 Configuration

### Redis Caching (Optional)
To enable Redis caching, update `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "Redis": "localhost:6379"
  }
}
```

### Logging
Logging is configured in `appsettings.json` using Serilog. Adjust log levels as needed:
```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning"
      }
    }
  }
}
```

## 📁 Project Structure

### Domain Layer
- **Entities**: Core business entities (Customer)
- **Enums**: Business enumerations (CustomerStatus)
- **Interfaces**: Repository and service contracts
- **Common**: Base classes and shared domain logic

### Application Layer
- **Commands**: Write operations (Create, Update, Delete)
- **Queries**: Read operations (GetAll, GetById)
- **DTOs**: Data Transfer Objects
- **Mappings**: AutoMapper profiles
- **Behaviors**: Cross-cutting concerns (Validation)
- **Interfaces**: Application service contracts

### Infrastructure Layer
- **Data**: EF Core DbContext and migrations
- **Identity**: User management and JWT token generation
- **Repositories**: Data access implementations
- **Caching**: Redis and in-memory cache services

### API Layer
- **Controllers**: REST API endpoints
- **Middleware**: Exception handling, logging
- **Services**: Current user service
- **Models**: API-specific models

## 🎯 Design Patterns & Principles

- **Clean Architecture**: Dependency inversion, separation of concerns
- **CQRS**: Command Query Responsibility Segregation
- **Repository Pattern**: Data access abstraction
- **Mediator Pattern**: Decoupled request/response handling
- **Dependency Injection**: Loose coupling and testability
- **SOLID Principles**: Single responsibility, Open/closed, etc.
- **Domain-Driven Design**: Rich domain models with business logic

## 🔄 Development Workflow

### Adding a New Entity

1. **Create Entity** in `TechSolutions.Domain/Entities`
2. **Add Repository Interface** in `TechSolutions.Domain/Interfaces`
3. **Implement Repository** in `TechSolutions.Infrastructure/Repositories`
4. **Configure Entity** in `ApplicationDbContext`
5. **Create DTOs** in `TechSolutions.Application/{Entity}/DTOs`
6. **Create Commands/Queries** in `TechSolutions.Application/{Entity}`
7. **Add Controller** in `TechSolutions.Api/Controllers`
8. **Create Migration**: `dotnet ef migrations add {MigrationName}`
9. **Update Database**: `dotnet ef database update`

### Database Migrations

Create a new migration:
```bash
cd TechSolutions.Api
dotnet ef migrations add MigrationName
```

Apply migrations:
```bash
dotnet ef database update
```

Rollback migration:
```bash
dotnet ef database update PreviousMigrationName
```

Remove last migration:
```bash
dotnet ef migrations remove
```

## 🐛 Troubleshooting

### Database Connection Issues
- Ensure SQL Server is running
- Verify connection string in `appsettings.json`
- Check if database exists: `dotnet ef database update`

### CORS Errors
- Verify Angular app is running on `http://localhost:4200`
- Check CORS policy in `Program.cs`

### JWT Token Issues
- Ensure JWT secret is at least 32 characters
- Verify token is included in Authorization header: `Bearer {token}`
- Check token expiration time

### Migration Errors
- Delete `Migrations` folder and recreate: `dotnet ef migrations add Initial`
- Ensure connection string is correct
- Check if database is accessible

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/amazing-feature`
3. Commit your changes: `git commit -m 'Add amazing feature'`
4. Push to the branch: `git push origin feature/amazing-feature`
5. Open a Pull Request

## 📝 Code Style

### Backend
- Follow [C# Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- Use meaningful variable and method names
- Keep methods small and focused
- Write XML documentation for public APIs

### Frontend
- Follow [Angular Style Guide](https://angular.io/guide/styleguide)
- Use TypeScript strict mode
- Implement reactive patterns with RxJS
- Keep components focused and reusable

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 👥 Authors

- Your Name - Initial work

## 🙏 Acknowledgments

- Clean Architecture by Robert C. Martin
- Domain-Driven Design by Eric Evans
- Angular Team for the amazing framework
- .NET Team for the robust platform

## 📞 Support

For support, email support@techsolutions.com or open an issue in the repository.

## 🗺️ Roadmap

- [ ] Add unit and integration tests
- [ ] Implement email notifications
- [ ] Add export functionality (PDF, Excel)
- [ ] Implement real-time updates with SignalR
- [ ] Add multi-tenancy support
- [ ] Implement advanced search and filtering
- [ ] Add audit log viewer
- [ ] Implement two-factor authentication
- [ ] Add API versioning
- [ ] Create Docker containers
- [ ] Add CI/CD pipeline

---

**Built with ❤️ using .NET 8 and Angular 19**


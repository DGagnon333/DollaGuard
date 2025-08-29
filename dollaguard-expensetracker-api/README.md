# DollaGuard Expense Tracker API

A C# ASP.NET Core Web API for tracking personal expenses and managing banking accounts with clean architecture principles.

## Features

- **User Authentication**: JWT-based authentication with user registration and login
- **Banking Account Management**: Connect and manage multiple banking accounts
- **Expense Tracking**: Track expenses with filtering, categorization, and merchant tracking
- **Third-party Integration**: Support for Wealthsimple Trade, NBC, and other banking providers
- **Clean Architecture**: Separation of concerns with Models, Infrastructure, and API layers

## Project Structure

```
dollaguard-expensetracker-api/
├── DollaGuard.Api/                 # Web API layer
│   ├── Controllers/                # API controllers
│   ├── Program.cs                  # Application configuration
│   ├── appsettings.json           # Configuration settings
│   └── Properties/                 # Launch settings and configuration
├── DollaGuard.Infrastructure/      # Data access and external services
│   ├── Data/                      # Entity Framework context
│   ├── Repositories/              # Data access layer
│   ├── Services/                  # Business logic services
│   └── Mapping/                   # AutoMapper profiles
├── DollaGuard.Models/             # Domain models and DTOs
│   ├── Entities/                  # Domain entities
│   └── DTOs/                      # Data transfer objects
├── README.md                      # This file - project overview
└── API_DOCUMENTATION.md           # Detailed API reference
```

### Solution Architecture

- **DollaGuard.Api**: Presentation layer with controllers and middleware
- **DollaGuard.Infrastructure**: Business logic, data access, and external services
- **DollaGuard.Models**: Domain entities and data transfer objects

### Key Dependencies

- **Entity Framework Core**: ORM for database operations
- **AutoMapper**: Object-to-object mapping
- **JWT Bearer**: Authentication and authorization
- **BCrypt.Net-Next**: Password hashing
- **Swashbuckle**: API documentation and testing

## Getting Started

### Prerequisites

- **.NET 9.0 SDK** - [Download here](https://dotnet.microsoft.com/download/dotnet/9.0)
- **SQL Server** - LocalDB for development (included with Visual Studio) or SQL Server Express
- **Visual Studio 2022** or **VS Code** with C# extension
- **Git** for version control

### Installation & Setup

1. **Clone the repository:**
   ```bash
   git clone <repository-url>
   cd DollaGuard
   ```

2. **Navigate to the solution directory:**
   ```bash
   cd dollaguard-expensetracker-api
   ```

3. **Restore NuGet packages:**
   ```bash
   dotnet restore
   ```

4. **Build the solution:**
   ```bash
   dotnet build
   ```

5. **Update database connection string** in `DollaGuard.Api/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DollaGuardExpenseTracker;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

6. **Run the application:**
   ```bash
   dotnet run --project DollaGuard.Api
   ```

### Database Setup

The API uses Entity Framework Core with SQL Server. The database will be created automatically on first run using the connection string in `appsettings.json`.

**Default Database:** `DollaGuardExpenseTracker` (LocalDB)
**Auto-creation:** Enabled for development environment

## Running the Project

### Development Mode

1. **Start the API:**
   ```bash
   cd dollaguard-expensetracker-api/DollaGuard.Api
   dotnet run
   ```

2. **Access the API:**
   - **API Base URL:** http://localhost:5274/api
   - **Swagger UI:** http://localhost:5274/swagger
   - **Health Check:** http://localhost:5274/health

3. **Environment Variables:**
   ```bash
   # Set environment (optional)
   set ASPNETCORE_ENVIRONMENT=Development
   # or
   $env:ASPNETCORE_ENVIRONMENT="Development"
   ```

### Production Mode

1. **Build for production:**
   ```bash
   dotnet publish -c Release -o ./publish
   ```

2. **Run production build:**
   ```bash
   cd publish
   dotnet DollaGuard.Api.dll
   ```

### Docker Support

1. **Build Docker image:**
   ```bash
   docker build -t dollaguard-api .
   ```

2. **Run Docker container:**
   ```bash
   docker run -p 8080:80 dollaguard-api
   ```

## VS Code Configuration

### Launch Configuration (launch.json)

Create `.vscode/launch.json` in your workspace root:

```json
{
  "version": "0.2.0",
  "configurations": [
    {
      "name": "Launch DollaGuard API",
      "type": "coreclr",
      "request": "launch",
      "preLaunchTask": "build",
      "program": "${workspaceFolder}/dollaguard-expensetracker-api/DollaGuard.Api/bin/Debug/net9.0/DollaGuard.Api.dll",
      "args": [],
      "cwd": "${workspaceFolder}/dollaguard-expensetracker-api/DollaGuard.Api",
      "stopAtEntry": false,
      "serverReadyAction": {
        "action": "openExternally",
        "pattern": "\\bNow listening on:\\s+(https?://\\S+)",
        "uriFormat": "%s/swagger"
      },
      "env": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      },
      "sourceFileMap": {
        "/Views": "${workspaceFolder}/Views"
      }
    },
    {
      "name": "Attach to .NET Process",
      "type": "coreclr",
      "request": "attach"
    }
  ]
}
```

### Tasks Configuration (tasks.json)

Create `.vscode/tasks.json`:

```json
{
  "version": "2.0.0",
  "tasks": [
    {
      "label": "build",
      "command": "dotnet",
      "type": "process",
      "args": [
        "build",
        "${workspaceFolder}/dollaguard-expensetracker-api/DollaGuard.Api/DollaGuard.Api.csproj",
        "/property:GenerateFullPaths=true",
        "/consoleloggerparameters:NoSummary"
      ],
      "problemMatcher": "$msCompile"
    },
    {
      "label": "publish",
      "command": "dotnet",
      "type": "process",
      "args": [
        "publish",
        "${workspaceFolder}/dollaguard-expensetracker-api/DollaGuard.Api/DollaGuard.Api.csproj",
        "/property:GenerateFullPaths=true",
        "/consoleloggerparameters:NoSummary"
      ],
      "problemMatcher": "$msCompile"
    },
    {
      "label": "watch",
      "command": "dotnet",
      "type": "process",
      "args": [
        "watch",
        "run",
        "--project",
        "${workspaceFolder}/dollaguard-expensetracker-api/DollaGuard.Api/DollaGuard.Api.csproj"
      ],
      "problemMatcher": "$msCompile"
    }
  ]
}
```

### Recommended Extensions

Install these VS Code extensions for the best development experience:

- **C#** by Microsoft
- **C# Extensions** by JosKreativ
- **NuGet Package Manager** by jmrog
- **REST Client** by Huachao Mao
- **Thunder Client** by Ranga Vadhineni
- **SQL Server (mssql)** by Microsoft

## Database Migrations

### Creating Migrations

1. **Navigate to the Infrastructure project:**
   ```bash
   cd dollaguard-expensetracker-api/DollaGuard.Infrastructure
   ```

2. **Create a new migration:**
   ```bash
   dotnet ef migrations add InitialCreate --startup-project ../DollaGuard.Api
   ```

3. **Create migration for specific changes:**
   ```bash
   dotnet ef migrations add AddUserProfile --startup-project ../DollaGuard.Api
   dotnet ef migrations add UpdateExpenseSchema --startup-project ../DollaGuard.Api
   ```

### Applying Migrations

1. **Update database to latest migration:**
   ```bash
   dotnet ef database update --startup-project ../DollaGuard.Api
   ```

2. **Update to specific migration:**
   ```bash
   dotnet ef database update MigrationName --startup-project ../DollaGuard.Api
   ```

3. **Rollback to previous migration:**
   ```bash
   dotnet ef database update PreviousMigrationName --startup-project ../DollaGuard.Api
   ```

### Managing Migrations

1. **List all migrations:**
   ```bash
   dotnet ef migrations list --startup-project ../DollaGuard.Api
   ```

2. **Remove last migration (if not applied):**
   ```bash
   dotnet ef migrations remove --startup-project ../DollaGuard.Api
   ```

3. **Generate SQL script:**
   ```bash
   dotnet ef migrations script --startup-project ../DollaGuard.Api
   ```

4. **Generate SQL script from specific migration:**
   ```bash
   dotnet ef migrations script FromMigrationName --startup-project ../DollaGuard.Api
   ```

### Migration Best Practices

1. **Always test migrations** on a copy of production data
2. **Use descriptive names** for migrations (e.g., `AddUserProfile`, `UpdateExpenseSchema`)
3. **Review generated migration files** before applying
4. **Backup database** before applying migrations in production
5. **Use transactions** for complex migrations

### Troubleshooting Migrations

1. **Reset database and recreate:**
   ```bash
   dotnet ef database drop --startup-project ../DollaGuard.Api
   dotnet ef database update --startup-project ../DollaGuard.Api
   ```

2. **Remove all migrations and start fresh:**
   ```bash
   # Remove Migrations folder
   rm -rf Migrations/
   
   # Create new initial migration
   dotnet ef migrations add InitialCreate --startup-project ../DollaGuard.Api
   
   # Update database
   dotnet ef database update --startup-project ../DollaGuard.Api
   ```

## API Endpoints

### Authentication

- `POST /api/auth/register` - User registration
- `POST /api/auth/login` - User login

### Banking Accounts

- `GET /api/bankingaccount` - Get user's banking accounts
- `GET /api/bankingaccount/{id}` - Get specific banking account
- `POST /api/bankingaccount` - Create new banking account
- `PUT /api/bankingaccount/{id}` - Update banking account
- `DELETE /api/bankingaccount/{id}` - Delete banking account
- `POST /api/bankingaccount/connect` - Connect to third-party banking provider

### Expenses

- `GET /api/expense` - Get user's expenses (with filtering)
- `GET /api/expense/{id}` - Get specific expense
- `POST /api/expense` - Create new expense
- `PUT /api/expense/{id}` - Update expense
- `DELETE /api/expense/{id}` - Delete expense
- `GET /api/expense/categories` - Get expense categories
- `GET /api/expense/merchants` - Get expense merchants

## Authentication

The API uses JWT (JSON Web Tokens) for authentication. Include the token in the Authorization header:

```
Authorization: Bearer <your-jwt-token>
```

## Expense Filtering

The expense endpoint supports various filters:

- `fromDate` - Filter expenses from a specific date
- `toDate` - Filter expenses up to a specific date
- `minAmount` - Minimum expense amount
- `maxAmount` - Maximum expense amount
- `category` - Filter by expense category
- `merchant` - Filter by merchant name
- `bankingAccountId` - Filter by banking account
- `transactionType` - Filter by transaction type
- `page` - Page number for pagination
- `pageSize` - Number of items per page

## Banking Integration

The API is designed to integrate with third-party banking providers:

- **Wealthsimple Trade**: Investment account integration
- **NBC**: National Bank of Canada integration
- **Extensible**: Easy to add new providers

## Testing & Debugging

### Testing the API

1. **Using Swagger UI:**
   - Navigate to http://localhost:5274/swagger
   - Test endpoints directly from the browser
   - View request/response schemas

2. **Using Thunder Client (VS Code Extension):**
   - Install Thunder Client extension
   - Create collections for different API operations
   - Save and reuse API requests

3. **Using curl commands:**
   ```bash
   # Test health endpoint
   curl http://localhost:5274/health
   
   # Test API endpoints (see API_DOCUMENTATION.md for examples)
   curl -X POST "http://localhost:5274/api/auth/register" \
     -H "Content-Type: application/json" \
     -d '{"email":"test@example.com","firstName":"Test","lastName":"User","password":"password123"}'
   ```

### Debugging

1. **Set breakpoints** in VS Code or Visual Studio
2. **Use launch.json configuration** for debugging
3. **Enable detailed logging** in `appsettings.Development.json`:
   ```json
   {
     "Logging": {
       "LogLevel": {
         "Default": "Information",
         "Microsoft.AspNetCore": "Warning",
         "Microsoft.EntityFrameworkCore.Database.Command": "Information"
       }
     }
   }
   ```

4. **Database debugging:**
   - Use SQL Server Management Studio (SSMS) for LocalDB
   - Monitor Entity Framework queries in console output
   - Check database connection in launch settings

### Common Issues & Solutions

1. **Port already in use:**
   ```bash
   # Find process using port 5274
   netstat -ano | findstr :5274
   
   # Kill process by PID
   taskkill /PID <PID> /F
   ```

2. **Database connection issues:**
   - Verify LocalDB is running: `sqllocaldb info`
   - Start LocalDB: `sqllocaldb start MSSQLLocalDB`
   - Check connection string in `appsettings.json`

3. **Build errors:**
   ```bash
   # Clean and rebuild
   dotnet clean
   dotnet restore
   dotnet build
   ```

## Development

### Adding New Banking Providers

1. Create a new service implementing `IBankingProvider`
2. Add provider-specific logic for account connection
3. Update the `BankingAccountService` to use the new provider

### Adding New Features

1. Create DTOs in the Models project
2. Implement business logic in the Infrastructure services
3. Create API endpoints in the Api controllers
4. Update AutoMapper profiles for new mappings

### Code Generation

1. **Generate controllers from models:**
   ```bash
   dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design
   dotnet tool install -g dotnet-aspnet-codegenerator
   dotnet aspnet-codegenerator controller -m ModelName -dc ApplicationDbContext -outDir Controllers
   ```

2. **Generate DTOs from entities:**
   - Use AutoMapper profiles for mapping
   - Create DTOs manually for complex scenarios
   - Consider using source generators for repetitive DTOs

## Security Considerations

- Passwords are hashed using BCrypt
- JWT tokens have configurable expiration
- All endpoints (except auth) require authentication
- User data is isolated by user ID

## Future Enhancements

- Budget planning and tracking
- Recurring expense management
- Expense analytics and reporting
- Multi-currency support
- Mobile app integration
- Webhook support for real-time updates

## Contributing

1. Follow clean architecture principles
2. Use DTOs for data transfer
3. Implement proper error handling
4. Add unit tests for new features
5. Update documentation

## Additional Documentation

- **[API Documentation](API_DOCUMENTATION.md)**: Complete API reference with endpoints, request/response schemas, and usage examples
- **[Entity Framework Migrations](https://docs.microsoft.com/en-us/ef/core/managing-schemas/migrations/)**: Official EF Core migration documentation
- **[ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)**: Official ASP.NET Core documentation

## License

This project is for personal use and learning purposes.

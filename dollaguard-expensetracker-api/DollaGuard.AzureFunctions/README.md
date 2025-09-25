# DollaGuard Azure Functions API

This is the Azure Functions implementation of the DollaGuard Expense Tracker API, migrated from ASP.NET Core Web API.

## Overview

The Azure Functions version provides the same functionality as the original Web API but leverages Azure Functions for serverless execution, offering better scalability and cost-effectiveness.

## Architecture

The project maintains the same clean architecture:
- **DollaGuard.AzureFunctions**: Azure Functions endpoints
- **DollaGuard.Infrastructure**: Business logic and services
- **DollaGuard.Models**: DTOs and data models

## Features

### Authentication Functions
- **POST** `/api/auth/register` - Register a new user
- **POST** `/api/auth/login` - Authenticate user and get JWT token

### Expense Functions
- **GET** `/api/expenses` - Get user expenses with optional filtering
- **GET** `/api/expenses/{id}` - Get specific expense by ID
- **POST** `/api/expenses` - Create new expense
- **PUT** `/api/expenses/{id}` - Update existing expense
- **DELETE** `/api/expenses/{id}` - Delete expense
- **GET** `/api/expenses/categories` - Get unique expense categories
- **GET** `/api/expenses/merchants` - Get unique merchant names

### Banking Account Functions
- **GET** `/api/banking-accounts` - Get user banking accounts
- **GET** `/api/banking-accounts/{id}` - Get specific banking account by ID
- **POST** `/api/banking-accounts` - Create new banking account
- **PUT** `/api/banking-accounts/{id}` - Update existing banking account
- **DELETE** `/api/banking-accounts/{id}` - Delete banking account (soft delete)
- **POST** `/api/banking-accounts/connect` - Connect to third-party banking provider

### Utility Functions
- **GET** `/api/health` - Health check endpoint
- **GET** `/api/` - API information and endpoint documentation

## Configuration

### Local Development

1. **local.settings.json** - Configure local settings:{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
    "ConnectionStrings:DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DollaGuardDb;Trusted_Connection=true;MultipleActiveResultSets=true;",
    "Jwt:Key": "your-super-secret-jwt-key-that-is-at-least-32-characters-long",
    "Jwt:Issuer": "DollaGuard",
    "Jwt:Audience": "DollaGuardUsers"
  }
}
2. **host.json** - Function host configuration with routing and timeouts

## Running the Application

### Prerequisites
- .NET 8 SDK
- Azure Functions Core Tools v4
- SQL Server LocalDB (for local development)

### Local Development# Navigate to the Azure Functions project
cd DollaGuard.AzureFunctions

# Restore dependencies
dotnet restore

# Run the functions locally
func start
The API will be available at `http://localhost:7071`

### Deployment to Azure
1. Create an Azure Function App with .NET 8 runtime
2. Configure application settings (connection strings, JWT settings)
3. Deploy using Azure Functions Core Tools or Visual Studio

## API Functions Overview

### AuthFunctions
Handles user authentication and registration:
- User registration with password hashing
- JWT token generation and validation
- Secure login process

###
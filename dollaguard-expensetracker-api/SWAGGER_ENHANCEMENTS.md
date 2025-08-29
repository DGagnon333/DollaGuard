# Swagger Enhancements for DollaGuard Expense Tracker API

## Overview

This document outlines the comprehensive Swagger/OpenAPI enhancements implemented for the DollaGuard Expense Tracker API, including JWT authentication support, custom styling, and comprehensive endpoint documentation.

## Features Implemented

### 1. JWT Authentication Integration

#### Security Scheme Configuration
- **Bearer Token Authentication**: Configured with proper security scheme
- **Authorization Header**: Automatically adds `Authorization: Bearer <token>` to protected endpoints
- **Security Requirements**: All protected endpoints require JWT authentication

#### Swagger Configuration
```csharp
options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
{
    Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
    Name = "Authorization",
    In = ParameterLocation.Header,
    Type = SecuritySchemeType.ApiKey,
    Scheme = "Bearer"
});

options.AddSecurityRequirement(new OpenApiSecurityRequirement
{
    {
        new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference
            {
                Type = ReferenceType.SecurityScheme,
                Id = "Bearer"
            }
        },
        Array.Empty<string>()
    }
});
```

### 2. Enhanced Swagger UI

#### Custom Styling
- **Branded Header**: Gradient background with DollaGuard branding
- **Color-coded Operations**: Different colors for GET, POST, PUT, DELETE operations
- **Responsive Design**: Mobile-friendly interface
- **Custom Scrollbars**: Styled scrollbars for better UX

#### Enhanced Features
- **Server Ready Actions**: Automatically opens Swagger UI when API starts
- **Deep Linking**: Direct links to specific endpoints
- **Filtering**: Search and filter endpoints
- **Request Duration**: Shows API response times
- **Extensions**: Displays additional OpenAPI extensions

### 3. Comprehensive Endpoint Documentation

#### Authentication Endpoints
- **POST /api/auth/register**: User registration with detailed examples
- **POST /api/auth/login**: User authentication with JWT response

#### Banking Account Endpoints
- **GET /api/bankingaccount**: List user's banking accounts
- **GET /api/bankingaccount/{id}**: Get specific account details
- **POST /api/bankingaccount**: Create new banking account
- **PUT /api/bankingaccount/{id}**: Update existing account
- **DELETE /api/bankingaccount/{id}**: Soft delete account
- **POST /api/bankingaccount/connect**: Connect to third-party provider

#### Expense Endpoints
- **GET /api/expense**: List expenses with filtering options
- **GET /api/expense/{id}**: Get specific expense details
- **POST /api/expense**: Create new expense
- **PUT /api/expense/{id}**: Update existing expense
- **DELETE /api/expense/{id}**: Delete expense
- **GET /api/expense/categories**: Get expense categories
- **GET /api/expense/merchants**: Get merchant names

### 4. Swagger Annotations

#### Controller-Level Annotations
```csharp
[SwaggerOperation(
    Summary = "Register a new user",
    Description = "Creates a new user account and returns a JWT token for authentication",
    OperationId = "RegisterUser",
    Tags = new[] { "Authentication" }
)]
[SwaggerResponse(200, "User registered successfully", typeof(AuthResponseDto))]
[SwaggerResponse(400, "Invalid input data or user already exists")]
[SwaggerResponse(500, "Internal server error")]
```

#### Response Documentation
- **HTTP Status Codes**: All possible responses documented
- **Response Types**: Proper type information for successful responses
- **Error Handling**: Comprehensive error response documentation
- **Authentication Requirements**: Clear indication of which endpoints require JWT

### 5. Custom Examples and Help

#### Request Examples
- **Pre-filled Forms**: Example data for all POST/PUT endpoints
- **Realistic Data**: Uses realistic examples (emails, amounts, dates)
- **Format Guidance**: Shows proper data formats (ISO dates, UUIDs)

#### Authentication Guide
- **Step-by-step Instructions**: How to get and use JWT tokens
- **Visual Indicators**: Clear authentication requirements
- **Error Explanations**: Common authentication issues and solutions

## File Structure

```
dollaguard-expensetracker-api/
├── DollaGuard.Api/
│   ├── Controllers/
│   │   ├── AuthController.cs          # Enhanced with Swagger annotations
│   │   ├── BankingAccountController.cs # Enhanced with Swagger annotations
│   │   └── ExpenseController.cs       # Enhanced with Swagger annotations
│   ├── Program.cs                     # Enhanced Swagger configuration
│   ├── wwwroot/
│   │   └── swagger-ui/
│   │       ├── custom.css             # Custom Swagger UI styling
│   │       └── custom.js              # Enhanced functionality
│   └── DollaGuard.Api.csproj         # Added Swagger packages
```

## Configuration Details

### Program.cs Enhancements
```csharp
builder.Services.AddSwaggerGen(options =>
{
    // API Information
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "DollaGuard Expense Tracker API",
        Version = "v1",
        Description = "A comprehensive API for tracking personal expenses and managing banking accounts",
        Contact = new OpenApiContact
        {
            Name = "DollaGuard Team",
            Email = "support@dollaguard.com"
        },
        License = new OpenApiLicense
        {
            Name = "Personal Use License"
        }
    });

    // JWT Authentication
    options.AddSecurityDefinition("Bearer", ...);
    options.AddSecurityRequirement(...);

    // XML Documentation
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});
```

### Swagger UI Configuration
```csharp
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "DollaGuard API v1");
    options.RoutePrefix = "swagger";
    options.DocumentTitle = "DollaGuard Expense Tracker API";
    options.DefaultModelsExpandDepth(2);
    options.DefaultModelExpandDepth(2);
    options.DisplayRequestDuration();
    options.EnableDeepLinking();
    options.EnableFilter();
    options.ShowExtensions();
    options.ShowCommonExtensions();
    
    // Custom styling
    options.InjectStylesheet("/swagger-ui/custom.css");
    options.InjectJavascript("/swagger-ui/custom.js");
});
```

## Usage Instructions

### 1. Accessing Swagger UI
- **URL**: http://localhost:5274/swagger
- **Authentication**: Click the "Authorize" button to enter JWT token
- **Token Format**: `Bearer YOUR_JWT_TOKEN`

### 2. Getting a JWT Token
1. Use the **POST /api/auth/register** endpoint to create an account
2. Use the **POST /api/auth/login** endpoint to get your token
3. Copy the token from the response
4. Click "Authorize" in Swagger UI and enter: `Bearer <your-token>`

### 3. Testing Protected Endpoints
- **Green Lock Icon**: Indicates endpoint requires authentication
- **Authorization Header**: Automatically added when token is provided
- **User Context**: All requests are made on behalf of the authenticated user

### 4. Custom Examples
- **Request Bodies**: Pre-filled with realistic example data
- **Parameters**: Shows expected data types and formats
- **Responses**: Displays sample response structures

## Benefits

### For Developers
- **Interactive Testing**: Test API endpoints directly from browser
- **Clear Documentation**: Comprehensive endpoint descriptions
- **Authentication Flow**: Easy JWT token management
- **Request/Response Examples**: Understand data formats quickly

### For API Consumers
- **Self-Service**: No need for external documentation
- **Real-time Testing**: Validate API behavior immediately
- **Authentication Guide**: Clear steps for getting started
- **Error Handling**: Understand possible response codes

### For Maintenance
- **Auto-generated**: Documentation stays in sync with code
- **Version Control**: Documentation changes tracked with code
- **Consistent Format**: Standardized API documentation
- **Easy Updates**: Modify annotations to update docs

## Future Enhancements

### Planned Features
- **Request/Response Examples**: More comprehensive examples
- **Schema Validation**: Real-time validation feedback
- **Performance Metrics**: Response time tracking
- **Usage Analytics**: API usage statistics

### Potential Additions
- **OAuth 2.0 Support**: Additional authentication methods
- **Rate Limiting Info**: Display rate limit headers
- **Webhook Documentation**: Real-time event documentation
- **SDK Generation**: Auto-generate client libraries

## Troubleshooting

### Common Issues
1. **JWT Token Expired**: Re-authenticate to get new token
2. **Authorization Errors**: Ensure token format is `Bearer <token>`
3. **CORS Issues**: Check browser console for CORS errors
4. **Swagger Not Loading**: Verify API is running on correct port

### Debug Steps
1. Check API health endpoint: `GET /health`
2. Verify Swagger endpoint: `GET /swagger`
3. Check browser console for JavaScript errors
4. Validate JWT token format and expiration

## Conclusion

The enhanced Swagger implementation provides a professional, user-friendly interface for the DollaGuard Expense Tracker API. With comprehensive JWT authentication support, custom styling, and detailed endpoint documentation, developers can easily understand, test, and integrate with the API.

The combination of automatic documentation generation, interactive testing capabilities, and clear authentication workflows makes this API accessible to both experienced developers and newcomers to the platform.

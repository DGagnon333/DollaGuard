# DollaGuard Expense Tracker API Documentation

## Table of Contents
- [Overview](#overview)
- [Base URL](#base-url)
- [Authentication](#authentication)
- [API Endpoints](#api-endpoints)
  - [Authentication](#authentication-endpoints)
  - [Banking Accounts](#banking-account-endpoints)
  - [Expenses](#expense-endpoints)
- [Data Models](#data-models)
- [Error Handling](#error-handling)
- [Usage Examples](#usage-examples)

## Overview

The DollaGuard Expense Tracker API is a RESTful service that provides comprehensive expense tracking and banking account management capabilities. The API follows REST principles and uses JWT tokens for authentication.

## Base URL

```
http://localhost:5274/api
```

## Authentication

The API uses JWT (JSON Web Token) authentication. Most endpoints require a valid JWT token in the Authorization header.

**Header Format:**
```
Authorization: Bearer <your-jwt-token>
```

**Token Expiration:** 7 days

## API Endpoints

### Authentication Endpoints

#### 1. User Registration

**POST** `/auth/register`

Creates a new user account.

**Request Body:**
```json
{
  "email": "user@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "password": "securePassword123"
}
```

**Response (200):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": "123e4567-e89b-12d3-a456-426614174000",
    "email": "user@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "createdAt": "2024-01-15T10:30:00Z",
    "updatedAt": "2024-01-15T10:30:00Z"
  }
}
```

**Error Responses:**
- `400 Bad Request` - Invalid input data
- `400 Bad Request` - User with this email already exists

#### 2. User Login

**POST** `/auth/login`

Authenticates a user and returns a JWT token.

**Request Body:**
```json
{
  "email": "user@example.com",
  "password": "securePassword123"
}
```

**Response (200):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": "123e4567-e89b-12d3-a456-426614174000",
    "email": "user@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "createdAt": "2024-01-15T10:30:00Z",
    "updatedAt": "2024-01-15T10:30:00Z"
  }
}
```

**Error Responses:**
- `401 Unauthorized` - Invalid email or password

### Banking Account Endpoints

*All banking account endpoints require authentication.*

#### 1. Get User Banking Accounts

**GET** `/bankingaccount`

Retrieves all active banking accounts for the authenticated user.

**Headers:**
```
Authorization: Bearer <jwt-token>
```

**Response (200):**
```json
[
  {
    "id": "456e7890-e89b-12d3-a456-426614174000",
    "userId": "123e4567-e89b-12d3-a456-426614174000",
    "accountName": "Main Checking",
    "institutionName": "Wealthsimple",
    "accountType": "Checking",
    "provider": "Wealthsimple Trade",
    "accountNumber": "****1234",
    "routingNumber": "****5678",
    "currentBalance": 2500.50,
    "isActive": true,
    "createdAt": "2024-01-15T10:30:00Z",
    "updatedAt": "2024-01-15T10:30:00Z"
  }
]
```

#### 2. Get Specific Banking Account

**GET** `/bankingaccount/{accountId}`

Retrieves a specific banking account by ID.

**Headers:**
```
Authorization: Bearer <jwt-token>
```

**Path Parameters:**
- `accountId` (string) - The unique identifier of the banking account

**Response (200):**
```json
{
  "id": "456e7890-e89b-12d3-a456-426614174000",
  "userId": "123e4567-e89b-12d3-a456-426614174000",
  "accountName": "Main Checking",
  "institutionName": "Wealthsimple",
  "accountType": "Checking",
  "provider": "Wealthsimple Trade",
  "accountNumber": "****1234",
  "routingNumber": "****5678",
  "currentBalance": 2500.50,
  "isActive": true,
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": "2024-01-15T10:30:00Z"
}
```

**Error Responses:**
- `404 Not Found` - Banking account not found

#### 3. Create Banking Account

**POST** `/bankingaccount`

Creates a new banking account for the authenticated user.

**Headers:**
```
Authorization: Bearer <jwt-token>
```

**Request Body:**
```json
{
  "accountName": "Savings Account",
  "institutionName": "NBC",
  "accountType": "Savings",
  "provider": "NBC",
  "accountNumber": "1234567890",
  "routingNumber": "0987654321",
  "currentBalance": 5000.00
}
```

**Response (201):**
```json
{
  "id": "789e0123-e89b-12d3-a456-426614174000",
  "userId": "123e4567-e89b-12d3-a456-426614174000",
  "accountName": "Savings Account",
  "institutionName": "NBC",
  "accountType": "Savings",
  "provider": "NBC",
  "accountNumber": "1234567890",
  "routingNumber": "0987654321",
  "currentBalance": 5000.00,
  "isActive": true,
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": "2024-01-15T10:30:00Z"
}
```

#### 4. Update Banking Account

**PUT** `/bankingaccount/{accountId}`

Updates an existing banking account.

**Headers:**
```
Authorization: Bearer <jwt-token>
```

**Path Parameters:**
- `accountId` (string) - The unique identifier of the banking account

**Request Body:**
```json
{
  "accountName": "Updated Account Name",
  "institutionName": "Updated Institution",
  "accountType": "Investment",
  "currentBalance": 7500.00,
  "isActive": true
}
```

**Response (200):**
```json
{
  "id": "789e0123-e89b-12d3-a456-426614174000",
  "userId": "123e4567-e89b-12d3-a456-426614174000",
  "accountName": "Updated Account Name",
  "institutionName": "Updated Institution",
  "accountType": "Investment",
  "provider": "NBC",
  "accountNumber": "1234567890",
  "routingNumber": "0987654321",
  "currentBalance": 7500.00,
  "isActive": true,
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": "2024-01-15T10:35:00Z"
}
```

**Error Responses:**
- `404 Not Found` - Banking account not found

#### 5. Delete Banking Account

**DELETE** `/bankingaccount/{accountId}`

Soft deletes a banking account (sets IsActive to false).

**Headers:**
```
Authorization: Bearer <jwt-token>
```

**Path Parameters:**
- `accountId` (string) - The unique identifier of the banking account

**Response (204):** No Content

**Error Responses:**
- `404 Not Found` - Banking account not found

#### 6. Connect Banking Account

**POST** `/bankingaccount/connect`

Connects to a third-party banking provider (placeholder for future integration).

**Headers:**
```
Authorization: Bearer <jwt-token>
```

**Request Body:**
```json
{
  "provider": "Wealthsimple Trade",
  "accountName": "Investment Account",
  "accountNumber": "INV123456",
  "routingNumber": "RTN789012"
}
```

**Response (201):**
```json
{
  "id": "abc12345-e89b-12d3-a456-426614174000",
  "userId": "123e4567-e89b-12d3-a456-426614174000",
  "accountName": "Investment Account",
  "institutionName": "Wealthsimple",
  "accountType": "Checking",
  "provider": "Wealthsimple Trade",
  "accountNumber": "INV123456",
  "routingNumber": "RTN789012",
  "currentBalance": 0.00,
  "isActive": true,
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": "2024-01-15T10:30:00Z"
}
```

### Expense Endpoints

*All expense endpoints require authentication.*

#### 1. Get User Expenses

**GET** `/expense`

Retrieves expenses for the authenticated user with optional filtering and pagination.

**Headers:**
```
Authorization: Bearer <jwt-token>
```

**Query Parameters:**
- `fromDate` (optional) - Filter expenses from this date (ISO 8601 format)
- `toDate` (optional) - Filter expenses up to this date (ISO 8601 format)
- `minAmount` (optional) - Minimum amount filter
- `maxAmount` (optional) - Maximum amount filter
- `category` (optional) - Filter by expense category
- `merchant` (optional) - Filter by merchant name
- `bankingAccountId` (optional) - Filter by banking account ID
- `transactionType` (optional) - Filter by transaction type (Debit, Credit, Transfer)
- `page` (optional) - Page number for pagination (default: 1)
- `pageSize` (optional) - Number of items per page (default: 20)

**Example Request:**
```
GET /api/expense?fromDate=2024-01-01&category=Food&page=1&pageSize=10
```

**Response (200):**
```json
[
  {
    "id": "def67890-e89b-12d3-a456-426614174000",
    "userId": "123e4567-e89b-12d3-a456-426614174000",
    "bankingAccountId": "456e7890-e89b-12d3-a456-426614174000",
    "description": "Grocery shopping",
    "amount": 125.50,
    "currency": "CAD",
    "transactionDate": "2024-01-15T10:30:00Z",
    "category": "Food & Dining",
    "merchant": "Walmart",
    "transactionType": "Debit",
    "notes": "Weekly groceries",
    "isRecurring": false,
    "recurrencePattern": null,
    "createdAt": "2024-01-15T10:30:00Z",
    "updatedAt": "2024-01-15T10:30:00Z",
    "bankingAccount": {
      "id": "456e7890-e89b-12d3-a456-426614174000",
      "accountName": "Main Checking",
      "institutionName": "Wealthsimple"
    }
  }
]
```

#### 2. Get Specific Expense

**GET** `/expense/{expenseId}`

Retrieves a specific expense by ID.

**Headers:**
```
Authorization: Bearer <jwt-token>
```

**Path Parameters:**
- `expenseId` (string) - The unique identifier of the expense

**Response (200):**
```json
{
  "id": "def67890-e89b-12d3-a456-426614174000",
  "userId": "123e4567-e89b-12d3-a456-426614174000",
  "bankingAccountId": "456e7890-e89b-12d3-a456-426614174000",
  "description": "Grocery shopping",
  "amount": 125.50,
  "currency": "CAD",
  "transactionDate": "2024-01-15T10:30:00Z",
  "category": "Food & Dining",
  "merchant": "Walmart",
  "transactionType": "Debit",
  "notes": "Weekly groceries",
  "isRecurring": false,
  "recurrencePattern": null,
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": "2024-01-15T10:30:00Z",
  "bankingAccount": {
    "id": "456e7890-e89b-12d3-a456-426614174000",
    "accountName": "Main Checking",
    "institutionName": "Wealthsimple"
  }
}
```

**Error Responses:**
- `404 Not Found` - Expense not found

#### 3. Create Expense

**POST** `/expense`

Creates a new expense for the authenticated user.

**Headers:**
```
Authorization: Bearer <jwt-token>
```

**Request Body:**
```json
{
  "bankingAccountId": "456e7890-e89b-12d3-a456-426614174000",
  "description": "Coffee shop",
  "amount": 4.50,
  "currency": "CAD",
  "transactionDate": "2024-01-15T10:30:00Z",
  "category": "Food & Dining",
  "merchant": "Starbucks",
  "transactionType": "Debit",
  "notes": "Morning coffee",
  "isRecurring": false,
  "recurrencePattern": null
}
```

**Response (201):**
```json
{
  "id": "ghi23456-e89b-12d3-a456-426614174000",
  "userId": "123e4567-e89b-12d3-a456-426614174000",
  "bankingAccountId": "456e7890-e89b-12d3-a456-426614174000",
  "description": "Coffee shop",
  "amount": 4.50,
  "currency": "CAD",
  "transactionDate": "2024-01-15T10:30:00Z",
  "category": "Food & Dining",
  "merchant": "Starbucks",
  "transactionType": "Debit",
  "notes": "Morning coffee",
  "isRecurring": false,
  "recurrencePattern": null,
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": "2024-01-15T10:30:00Z",
  "bankingAccount": {
    "id": "456e7890-e89b-12d3-a456-426614174000",
    "accountName": "Main Checking",
    "institutionName": "Wealthsimple"
  }
}
```

#### 4. Update Expense

**PUT** `/expense/{expenseId}`

Updates an existing expense.

**Headers:**
```
Authorization: Bearer <jwt-token>
```

**Path Parameters:**
- `expenseId` (string) - The unique identifier of the expense

**Request Body:**
```json
{
  "description": "Updated coffee shop",
  "amount": 5.25,
  "transactionDate": "2024-01-15T10:30:00Z",
  "category": "Food & Dining",
  "merchant": "Starbucks",
  "notes": "Updated morning coffee",
  "isRecurring": true,
  "recurrencePattern": "Daily"
}
```

**Response (200):**
```json
{
  "id": "ghi23456-e89b-12d3-a456-426614174000",
  "userId": "123e4567-e89b-12d3-a456-426614174000",
  "bankingAccountId": "456e7890-e89b-12d3-a456-426614174000",
  "description": "Updated coffee shop",
  "amount": 5.25,
  "currency": "CAD",
  "transactionDate": "2024-01-15T10:30:00Z",
  "category": "Food & Dining",
  "merchant": "Starbucks",
  "transactionType": "Debit",
  "notes": "Updated morning coffee",
  "isRecurring": true,
  "recurrencePattern": "Daily",
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": "2024-01-15T10:35:00Z",
  "bankingAccount": {
    "id": "456e7890-e89b-12d3-a456-426614174000",
    "accountName": "Main Checking",
    "institutionName": "Wealthsimple"
  }
}
```

**Error Responses:**
- `404 Not Found` - Expense not found

#### 5. Delete Expense

**DELETE** `/expense/{expenseId}`

Permanently deletes an expense.

**Headers:**
```
Authorization: Bearer <jwt-token>
```

**Path Parameters:**
- `expenseId` (string) - The unique identifier of the expense

**Response (204):** No Content

**Error Responses:**
- `404 Not Found` - Expense not found

#### 6. Get Expense Categories

**GET** `/expense/categories`

Retrieves all unique expense categories for the authenticated user.

**Headers:**
```
Authorization: Bearer <jwt-token>
```

**Response (200):**
```json
[
  "Food & Dining",
  "Transportation",
  "Shopping",
  "Entertainment",
  "Utilities",
  "Healthcare"
]
```

#### 7. Get Expense Merchants

**GET** `/expense/merchants`

Retrieves all unique merchant names for the authenticated user.

**Headers:**
```
Authorization: Bearer <jwt-token>
```

**Response (200):**
```json
[
  "Walmart",
  "Starbucks",
  "Shell",
  "Netflix",
  "Hydro Quebec"
]
```

## Data Models

### User
```json
{
  "id": "string (UUID)",
  "email": "string (max 100 chars)",
  "firstName": "string (max 100 chars)",
  "lastName": "string (max 100 chars)",
  "passwordHash": "string",
  "createdAt": "datetime",
  "updatedAt": "datetime"
}
```

### Banking Account
```json
{
  "id": "string (UUID)",
  "userId": "string (UUID)",
  "accountName": "string (max 100 chars)",
  "institutionName": "string (max 100 chars)",
  "accountType": "string (max 50 chars)",
  "provider": "string (max 50 chars)",
  "accountNumber": "string (max 100 chars, optional)",
  "routingNumber": "string (max 100 chars, optional)",
  "currentBalance": "decimal (18,2)",
  "accessToken": "string (optional)",
  "refreshToken": "string (optional)",
  "tokenExpiresAt": "datetime (optional)",
  "isActive": "boolean",
  "createdAt": "datetime",
  "updatedAt": "datetime"
}
```

### Expense
```json
{
  "id": "string (UUID)",
  "userId": "string (UUID)",
  "bankingAccountId": "string (UUID, optional)",
  "description": "string (max 200 chars)",
  "amount": "decimal (18,2)",
  "currency": "string (max 3 chars, default: CAD)",
  "transactionDate": "datetime",
  "category": "string (max 100 chars, optional)",
  "merchant": "string (max 100 chars, optional)",
  "transactionType": "string (max 50 chars, default: Debit)",
  "notes": "string (max 500 chars, optional)",
  "isRecurring": "boolean (default: false)",
  "recurrencePattern": "string (max 50 chars, optional)",
  "createdAt": "datetime",
  "updatedAt": "datetime"
}
```

## Error Handling

The API returns standard HTTP status codes and error messages in JSON format.

### Common Error Responses

**400 Bad Request:**
```json
{
  "message": "Invalid input data or business rule violation"
}
```

**401 Unauthorized:**
```json
{
  "message": "Authentication required or invalid token"
}
```

**404 Not Found:**
```json
{
  "message": "Resource not found"
}
```

**500 Internal Server Error:**
```json
{
  "message": "An error occurred while processing your request"
}
```

## Usage Examples

### Complete Workflow Example

1. **Register a new user:**
```bash
curl -X POST "http://localhost:5274/api/auth/register" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "password": "securePassword123"
  }'
```

2. **Login to get JWT token:**
```bash
curl -X POST "http://localhost:5274/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": "securePassword123"
  }'
```

3. **Create a banking account:**
```bash
curl -X POST "http://localhost:5274/api/bankingaccount" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "accountName": "Main Checking",
    "institutionName": "Wealthsimple",
    "accountType": "Checking",
    "provider": "Wealthsimple Trade",
    "currentBalance": 1000.00
  }'
```

4. **Add an expense:**
```bash
curl -X POST "http://localhost:5274/api/expense" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "bankingAccountId": "BANKING_ACCOUNT_ID",
    "description": "Grocery shopping",
    "amount": 75.50,
    "currency": "CAD",
    "transactionDate": "2024-01-15T10:30:00Z",
    "category": "Food & Dining",
    "merchant": "Walmart"
  }'
```

5. **Get filtered expenses:**
```bash
curl -X GET "http://localhost:5274/api/expense?fromDate=2024-01-01&category=Food&page=1&pageSize=10" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

### Supported Banking Providers

- **Wealthsimple Trade** - Investment and banking services
- **NBC (National Bank of Canada)** - Traditional banking
- **RBC** - Royal Bank of Canada
- **TD Bank** - Toronto-Dominion Bank
- **Scotiabank** - Bank of Nova Scotia

### Expense Categories

- Food & Dining
- Transportation
- Shopping
- Entertainment
- Utilities
- Healthcare
- Education
- Travel

### Transaction Types

- **Debit** - Money going out (default)
- **Credit** - Money coming in
- **Transfer** - Money moving between accounts

## Rate Limiting

Currently, no rate limiting is implemented. This may be added in future versions.

## CORS Policy

The API allows all origins, methods, and headers for development purposes. In production, this should be restricted to specific domains.

## Development Notes

- The API runs on .NET 9.0
- Uses Entity Framework Core with SQL Server
- JWT tokens expire after 7 days
- Database is automatically created on first run
- All timestamps are in UTC
- Soft delete is used for banking accounts (IsActive flag)
- Hard delete is used for expenses

## Future Enhancements

- Real-time banking integration with Plaid or similar services
- Budget planning and tracking
- Expense analytics and reporting
- Recurring expense management
- Export functionality (CSV, PDF)
- Mobile app support
- Multi-currency support
- Receipt image upload and storage

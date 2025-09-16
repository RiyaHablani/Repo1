# JWT Authentication Implementation Guide

## Overview
The WordWell API now implements JWT (JSON Web Token) authentication for all protected endpoints. This guide explains how to use the authentication system.

## Authentication Flow

### 1. Login to Get JWT Token
**Endpoint:** `POST /api/auth/login`

**Request Body:**
```json
{
  "username": "admin",
  "password": "anypassword"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": 1,
    "username": "admin",
    "email": "admin@wordwell.com",
    "role": "Admin"
  }
}
```

### 2. Use JWT Token in Protected Endpoints
Include the JWT token in the Authorization header for all protected endpoints:

**Header:**
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

## Available Users for Testing
- **Username:** `admin` - Role: Admin
- **Username:** `author1` - Role: Author  
- **Username:** `author2` - Role: Author
- **Username:** `user1` - Role: Standard User
- **Username:** `user2` - Role: Standard User

*Note: For demo purposes, any non-empty password is accepted.*

## Protected Endpoints

### Books API
- `GET /api/books` - Get books with pagination and filtering
- `GET /api/books/{id}` - Get book by ID
- `POST /api/books` - Create new book
- `PUT /api/books/{id}` - Update book
- `DELETE /api/books/{id}` - Delete book

### Users API
- `GET /api/users` - Get users with pagination and filtering
- `GET /api/users/{id}` - Get user by ID
- `GET /api/users/roles` - Get all available roles

### Authentication Test
- `GET /api/auth/test` - Test if JWT authentication is working

## Example Usage with cURL

### 1. Login
```bash
curl -X POST "https://localhost:7000/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{"username": "admin", "password": "password123"}'
```

### 2. Use Token to Access Protected Endpoint
```bash
curl -X GET "https://localhost:7000/api/books?pageNumber=1&pageSize=5" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN_HERE"
```

### 3. Test Authentication
```bash
curl -X GET "https://localhost:7000/api/auth/test" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN_HERE"
```

## Swagger UI Integration
The Swagger UI is configured to support JWT authentication:

1. Click the "Authorize" button in Swagger UI
2. Enter `Bearer YOUR_JWT_TOKEN_HERE` in the value field
3. Click "Authorize"
4. Now you can test all protected endpoints directly from Swagger UI

## JWT Token Details
- **Algorithm:** HMAC SHA256
- **Expiration:** 1 hour
- **Claims:** User ID, Username, Email, Role
- **Issuer:** WordWell
- **Audience:** WordWellUsers

## Error Responses
- **401 Unauthorized:** Invalid or missing JWT token
- **403 Forbidden:** Valid token but insufficient permissions
- **500 Internal Server Error:** Server-side error

## Security Notes
- JWT tokens expire after 1 hour
- Store tokens securely on the client side
- Never expose JWT tokens in URLs or logs
- In production, use HTTPS for all API calls
- Consider implementing token refresh mechanism for production use

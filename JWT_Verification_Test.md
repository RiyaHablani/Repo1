# JWT Authentication Verification Guide

## Quick Verification Steps

### Step 1: Start the Application
```bash
dotnet run
```
The application will start on `https://localhost:7000`

### Step 2: Test Authentication Flow

#### A. Test Login (Get JWT Token)
**Request:**
```bash
curl -X POST "https://localhost:7000/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{"username": "admin", "password": "password123"}'
```

**Expected Response:**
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

#### B. Test Protected Endpoint Without Token (Should Fail)
**Request:**
```bash
curl -X GET "https://localhost:7000/api/books"
```

**Expected Response:**
```
401 Unauthorized
```

#### C. Test Protected Endpoint With Token (Should Work)
**Request:**
```bash
curl -X GET "https://localhost:7000/api/books" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN_FROM_STEP_A"
```

**Expected Response:**
```json
{
  "data": [...],
  "totalCount": 5,
  "pageNumber": 1,
  "pageSize": 10,
  "totalPages": 1,
  "hasPreviousPage": false,
  "hasNextPage": false
}
```

#### D. Test Authentication Verification Endpoint
**Request:**
```bash
curl -X GET "https://localhost:7000/api/auth/test" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN_FROM_STEP_A"
```

**Expected Response:**
```json
{
  "message": "Authentication successful!",
  "userId": "1",
  "username": "admin",
  "role": "Admin"
}
```

### Step 3: Test Different User Roles

#### Test Author User
```bash
# Login as author
curl -X POST "https://localhost:7000/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{"username": "author1", "password": "password123"}'

# Use the returned token to access protected endpoints
curl -X GET "https://localhost:7000/api/books" \
  -H "Authorization: Bearer AUTHOR_TOKEN_HERE"
```

#### Test Standard User
```bash
# Login as standard user
curl -X POST "https://localhost:7000/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{"username": "user1", "password": "password123"}'

# Use the returned token to access protected endpoints
curl -X GET "https://localhost:7000/api/books" \
  -H "Authorization: Bearer USER_TOKEN_HERE"
```

### Step 4: Test Token Expiration
1. Wait for 1 hour (token expires)
2. Try to access protected endpoint with expired token
3. Should get `401 Unauthorized`

### Step 5: Test Invalid Token
```bash
curl -X GET "https://localhost:7000/api/books" \
  -H "Authorization: Bearer invalid_token_here"
```
**Expected:** `401 Unauthorized`

## Using Swagger UI (Recommended)

1. **Open:** `https://localhost:7000` in browser
2. **Click:** "Authorize" button (lock icon)
3. **Enter:** `Bearer YOUR_JWT_TOKEN_HERE`
4. **Click:** "Authorize"
5. **Test:** Any protected endpoint

## Available Test Users

| Username | Password | Role |
|----------|----------|------|
| admin | any | Admin |
| author1 | any | Author |
| author2 | any | Author |
| user1 | any | Standard User |
| user2 | any | Standard User |

## Expected Behavior

### ✅ What Should Work:
- Login with valid credentials returns JWT token
- Protected endpoints work with valid JWT token
- Different user roles can access endpoints
- Token contains correct user information
- Swagger UI shows "Authorize" button

### ❌ What Should Fail:
- Accessing protected endpoints without token (401)
- Using invalid/expired token (401)
- Login with invalid credentials (401)

## Troubleshooting

### If Authentication Fails:
1. Check if JWT token is properly formatted: `Bearer TOKEN`
2. Verify token hasn't expired (1 hour lifetime)
3. Check if user exists in UserRepository
4. Verify JWT configuration in appsettings.json

### If Swagger UI Doesn't Show Authorize Button:
1. Check if JWT configuration is correct in Program.cs
2. Verify Swagger security definition is properly set up
3. Restart the application

## JWT Token Details
- **Algorithm:** HMAC SHA256
- **Expiration:** 1 hour
- **Claims:** User ID, Username, Email, Role
- **Issuer:** WordWell
- **Audience:** WordWellUsers

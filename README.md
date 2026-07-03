# SafeVault ASP.NET Security Project

## Vulnerabilities Identified
- SQL Injection → Prevented using Entity Framework LINQ queries.
- XSS → Prevented with input validation attributes.
- Weak Authentication → Fixed with bcrypt hashing and JWT tokens.
- Over-permissive access → Fixed with role-based authorization.

## Copilot’s Role
- Suggested secure patterns for JWT authentication.
- Helped scaffold RBAC middleware.
- Assisted in debugging validation logic.

## How to Run
```bash
dotnet restore
dotnet run
dotnet test

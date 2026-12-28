# Secure Authentication and Role-Based Access Management

*A business-focused application for secure account management and controlled access to administrative features.*

Copyright © 2026 [Business Name]. All rights reserved.

## Overview

Security and Authentication is an ASP.NET Core MVC application that demonstrates account registration, sign-in, and role-based access to administrative features. It provides a foundation for a business application that requires controlled access to protected areas.

## Business Capabilities

- Register accounts using an email address and password.
- Authenticate users and manage sign-in and sign-out.
- Assign new registrants the standard `User` role.
- Restrict the administrative dashboard to users in the `Admin` role.
- Provision an administrator using deployment-supplied configuration.

## Access and Security

ASP.NET Core Identity manages user credentials, authentication cookies, and role membership. Registration and sign-in forms use server-side model validation and anti-forgery protection. The application uses Identity with Entity Framework Core and does not compose SQL statements from user input.

Public registration does not grant administrator privileges. The application creates the `User` and `Admin` roles during startup. To provision an administrator, provide both `AdminUser__Email` and `AdminUser__Password` as environment variables or through an approved secret store. The password must satisfy the configured Identity requirements and the sign-in form's validation rules.

## Requirements

- .NET 10 SDK
- Windows PowerShell or another supported command shell

## Run Locally

Restore dependencies and start the HTTPS profile:

```powershell
dotnet restore
$env:AdminUser__Email = "admin@yourcompany.example"
$env:AdminUser__Password = "<replace-with-a-strong-secret>"
dotnet run --launch-profile https
```

Replace the sample email and password with values appropriate for the local environment. Do not commit credentials to source control.

The HTTPS profile is configured at `https://localhost:7296`. Open `/Account/Login` to sign in or `/Account/Register` to create a standard user account. After signing in with the provisioned administrator account, open `/Admin/Dashboard`.

## Run Security Tests

Run the focused validation and authorization tests with:

```powershell
dotnet test Tests\security-and-authentication.Tests.csproj
```

The tests cover malformed email input, password confirmation and length validation, role-based dashboard access, and anti-forgery validation for registration.

## Operational Considerations

The current application uses an in-memory database. User accounts and role data are not persistent and are lost when the application stops. This configuration is suitable for development and demonstration, not production use.

Before production deployment, replace the in-memory provider with a supported persistent database, protect credentials with the deployment platform's secret management, and validate the final configuration and security controls in the target environment. The current security tests do not exercise SQL behavior against a relational database.

## Copyright

Copyright © 2026 [Business Name]. All rights reserved.

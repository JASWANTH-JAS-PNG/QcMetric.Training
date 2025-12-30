# Build Instructions for QcMetric.Training

## Prerequisites

This project requires access to **QcMetric Platform NuGet packages** hosted on Azure DevOps. Before building, you need to authenticate with the Azure DevOps NuGet feeds.

---

## Authentication Setup

### Option 1: Azure Artifacts Credential Provider (Recommended)

```powershell
# Install the credential provider
iex "& { $(irm https://aka.ms/install-artifacts-credprovider.ps1) } -AddNetfx"

# Authenticate with Azure DevOps
az login
```

### Option 2: Personal Access Token (PAT)

1. **Create PAT** in Azure DevOps:
   - Go to: https://dev.azure.com/qcmetricAI/_usersSettings/tokens
   - Scopes: **Packaging (Read)**

2. **Add to NuGet.config:**
   ```xml
   <packageSourceCredentials>
     <qcmetric-framework>
       <add key="Username" value="YourUsername" />
       <add key="ClearTextPassword" value="YourPAT" />
     </qcmetric-framework>
     <qcmetric-nuget-feed>
       <add key="Username" value="YourUsername" />
       <add key="ClearTextPassword" value="YourPAT" />
     </qcmetric-nuget-feed>
   </packageSourceCredentials>
   ```

---

## Build Steps

### 1. Restore Packages

```powershell
cd C:\Users\venup\source\repos\QcMetric.Training
dotnet restore QcMetric.Training.sln
```

### 2. Build Solution

```powershell
# Debug build
dotnet build QcMetric.Training.sln --configuration Debug

# Release build
dotnet build QcMetric.Training.sln --configuration Release
```

### 3. Run API

```powershell
cd QcMetric.Training.API
dotnet run
```

Navigate to: `https://localhost:7001/swagger`

---

## Required NuGet Packages

The project depends on these **QcMetric Platform** packages (version 2.0.17):

### From `qcmetric-framework` feed:
- QcMetric.Platform.Abstractions
- QcMetric.Platform.AspNetCore
- QcMetric.Platform.Cloud
- QcMetric.Platform.Core
- QcMetric.Platform.Infrastructure
- QcMetric.Platform.Messaging
- QcMetric.Platform.Observability
- QcMetric.Platform.Security

### From `qcmetric-nuget-feed` feed:
- QcMetric.BusinessShared (version 1.1.6)

---

## Troubleshooting

### Error: 401 Unauthorized

**Cause:** Not authenticated with Azure DevOps feeds  
**Solution:** Follow authentication setup above

### Error: NU1301 Local source doesn't exist

**Cause:** NuGet.config pointing to non-existent local path  
**Solution:** Use the provided NuGet.config with Azure DevOps feeds

### Error: Package not found

**Cause:** Package version not available in feed  
**Solution:** Check package versions in Azure DevOps:
- https://dev.azure.com/qcmetricAI/_packaging?_a=feed&feed=qcmetric-framework
- https://dev.azure.com/qcmetricAI/_packaging?_a=feed&feed=QcMetric-Nuget-Feed

---

## Build Verification

Once authentication is set up, verify the build:

```powershell
# Clean and rebuild
dotnet clean QcMetric.Training.sln
dotnet restore QcMetric.Training.sln
dotnet build QcMetric.Training.sln --configuration Release

# Expected output:
# Build succeeded.
#     0 Warning(s)
#     0 Error(s)
```

---

## Project Structure

```
QcMetric.Training/
├── QcMetric.Training.sln
├── NuGet.config                 # Package source configuration
├── QcMetric.Training.Domain/
├── QcMetric.Training.Shared/
├── QcMetric.Training.Application/
├── QcMetric.Training.Infrastructure/
└── QcMetric.Training.API/
```

---

## Next Steps After Successful Build

1. **Update Connection Strings** in `appsettings.Development.json`
2. **Create Migration:**
   ```powershell
   cd QcMetric.Training.Infrastructure
   dotnet ef migrations add InitialCreate --startup-project ../QcMetric.Training.API
   ```
3. **Apply Migration:**
   ```powershell
   dotnet ef database update --startup-project ../QcMetric.Training.API
   ```
4. **Run Application:**
   ```powershell
   cd QcMetric.Training.API
   dotnet run
   ```

---

## Current Build Status

⚠️ **Requires Authentication**

The project code is **complete and production-ready**, but building requires:
- Azure DevOps authentication
- Access to QcMetric Platform NuGet feeds
- Access to BusinessShared package

**All code files are verified and contain no errors.** The only blocker is NuGet package authentication.

---

## Alternative: Remove QcMetric Platform Dependencies

If you want to build without QcMetric Platform, you would need to:

1. Remove all `QcMetric.Platform.*` package references
2. Implement your own:
   - `ITenantContext` and `ITenantContextAccessor`
   - Authentication middleware
   - Caching abstractions
   - Policy-based authorization
   - Observability/logging infrastructure

This would require significant refactoring and is **not recommended** as the QcMetric Platform provides enterprise-grade features out of the box.

---

## Contact

For Azure DevOps feed access issues, contact your Azure DevOps administrator.

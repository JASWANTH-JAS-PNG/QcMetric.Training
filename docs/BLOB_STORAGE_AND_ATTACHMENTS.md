# Blob Storage and Attachment Integration Guide

## Overview

This document describes the integration pattern between:
- **BusinessShared** - `IAttachmentService` for attachment metadata management
- **QcMetric.Platform.Cloud** - `ICloudStorage` (Azure Blob Storage) for file storage
- **ITenantInfo** - Tenant context abstraction for multi-tenant operations

## Core Principle

**Microservices should NEVER pass raw connection strings to BusinessShared or QcMetric.Platform services. Always use the `ITenantInfo` abstraction pattern.**

The flow is:
1. Microservice creates `ITenantInfo` using `ITenantInfoFactory.Create()`
2. Microservice passes `ITenantInfo` to BusinessShared/Platform services
3. BusinessShared/Platform internally resolves the connection string from `ITenantInfo.TenantConnectionString`
4. Microservice never sees or handles connection strings directly

---

## ITenantInfo Interface

```csharp
// Location: BusinessShared/Interfaces/ITenantInfo.cs
public interface ITenantInfo
{
    /// <summary>Current tenant identifier (TenantId from JWT)</summary>
    string? TenantId { get; set; }
    
    /// <summary>Display name for tenant</summary>
    string? DisplayName { get; set; }
    
    /// <summary>Current user identifier (UserId from JWT)</summary>
    string? UserId { get; set; }
    
    /// <summary>plant location for multi-location tenants</summary>
    string? PlantLocationId { get; set; }
    
    /// <summary>
    /// Tenant database connection string.
    /// ⚠️ IMPORTANT: This is resolved by the framework/BusinessShared - NOT set by microservice!
    /// </summary>
    string TenantConnectionString { get; set; }
}
```

---

## ITenantInfoFactory Usage

### Registration (Done by Platform)

```csharp
// Program.cs - Platform registration handles this
builder.Services.AddQcMetricPlatform(builder.Configuration, platform =>
{
    platform
        .WithBusinessSharedTenantFactory<SharedMetadataDbContext>()  // Registers ITenantInfoFactory
        // ... other configurations
});
```

### Usage in Controllers/Handlers

```csharp
public class FilesController : ControllerBase
{
    private readonly ITenantInfoFactory _tenantInfoFactory;
    private readonly IAttachmentService _attachmentService;
    private readonly ICloudStorage _cloudStorage;

    public FilesController(
        ITenantInfoFactory tenantInfoFactory,
        IAttachmentService attachmentService,
        ICloudStorage cloudStorage)
    {
        _tenantInfoFactory = tenantInfoFactory;
        _attachmentService = attachmentService;
        _cloudStorage = cloudStorage;
    }

    [HttpGet("{attachmentId}")]
    public async Task<ActionResult> GetAttachment(Guid attachmentId, CancellationToken ct)
    {
        // ✅ CORRECT: Create ITenantInfo from factory
        var tenantInfo = _tenantInfoFactory.Create();
        
        // ✅ CORRECT: Pass tenantInfo to service
        var attachment = await _attachmentService.GetAttachmentAsync(tenantInfo, attachmentId, ct);
        
        if (attachment == null)
            return NotFound();
        
        return Ok(attachment);
    }
}
```

---

## IAttachmentService API

### Purpose
Manages attachment metadata in tenant databases. Stores file metadata (filename, path, size, etc.) in SQL database tables.

### Available Methods

```csharp
public interface IAttachmentService
{
    // ===== ATTACHMENT CRUD =====
    
    /// <summary>Get single attachment by ID</summary>
    Task<AttachmentResult?> GetAttachmentAsync(
        ITenantInfo tenantInfo, 
        Guid attachmentId, 
        CancellationToken cancellationToken = default);
    
    /// <summary>Get all attachments for a group</summary>
    Task<List<AttachmentResult>> GetAttachmentsByGroupIdAsync(
        ITenantInfo tenantInfo, 
        Guid groupId, 
        CancellationToken cancellationToken = default);
    
    /// <summary>Save new attachment (standalone, no group)</summary>
    Task<AttachmentResult> SaveAttachmentAsync(
        ITenantInfo tenantInfo, 
        SaveAttachmentRequest request, 
        CancellationToken cancellationToken = default);
    
    /// <summary>Add attachment to existing group</summary>
    Task<AttachmentResult> SaveAttachmentToGroupAsync(
        ITenantInfo tenantInfo, 
        Guid groupId, 
        SaveAttachmentRequest request, 
        CancellationToken cancellationToken = default);
    
    /// <summary>Update existing attachment metadata</summary>
    Task<AttachmentResult> UpdateAttachmentAsync(
        ITenantInfo tenantInfo, 
        Guid attachmentId, 
        UpdateAttachmentRequest request, 
        CancellationToken cancellationToken = default);
    
    /// <summary>Soft delete attachment</summary>
    Task<bool> DeleteAttachmentAsync(
        ITenantInfo tenantInfo, 
        Guid attachmentId, 
        CancellationToken cancellationToken = default);

    // ===== ATTACHMENT GROUP CRUD =====
    
    /// <summary>Get attachment group with all attachments</summary>
    Task<AttachmentGroupResult?> GetAttachmentGroupAsync(
        ITenantInfo tenantInfo, 
        Guid groupId, 
        CancellationToken cancellationToken = default);
    
    /// <summary>Create new attachment group with attachments</summary>
    Task<AttachmentGroupResult> SaveAttachmentGroupAsync(
        ITenantInfo tenantInfo, 
        SaveAttachmentGroupRequest request, 
        CancellationToken cancellationToken = default);
    
    /// <summary>Update attachment group metadata</summary>
    Task<AttachmentGroupResult> UpdateAttachmentGroupAsync(
        ITenantInfo tenantInfo, 
        Guid groupId, 
        UpdateAttachmentGroupRequest request, 
        CancellationToken cancellationToken = default);
    
    /// <summary>Soft delete attachment group and all attachments</summary>
    Task<bool> DeleteAttachmentGroupAsync(
        ITenantInfo tenantInfo, 
        Guid groupId, 
        CancellationToken cancellationToken = default);
}
```

### Request/Response Models

```csharp
// Save Attachment Request
public class SaveAttachmentRequest
{
    public string FileName { get; set; } = string.Empty;
    public string? OriginalName { get; set; }
    public string? MimeType { get; set; }
    public string? Url { get; set; }
    public string? StoragePath { get; set; }
    public long FileSize { get; set; }
    public string? ContainerName { get; set; }
    public string? FileExtension { get; set; }
    public bool VisibleFlag { get; set; } = true;
    public bool ShareFlag { get; set; }
    public string? Description { get; set; }
    public string? Metadata { get; set; }  // JSON string for custom metadata
}

// Attachment Result
public class AttachmentResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public Guid AttachmentId { get; set; }
    public Guid? GroupId { get; set; }
    public string? FileName { get; set; }
    public string? OriginalName { get; set; }
    public string? MimeType { get; set; }
    public string? Url { get; set; }
    public string? StoragePath { get; set; }
    public long FileSize { get; set; }
    public string? ContainerName { get; set; }
}

// Attachment Group Result
public class AttachmentGroupResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public Guid GroupId { get; set; }
    public string? Name { get; set; }
    public string? Category { get; set; }
    public List<AttachmentResult> Attachments { get; set; } = new();
}
```

---

## ICloudStorage API (Azure Blob Storage)

### Purpose
Provides cloud storage operations for file upload/download. The Azure implementation is in `QcMetric.Platform.Cloud`.

### Basic Operations

```csharp
public interface ICloudStorage
{
    // ===== BASIC BLOB OPERATIONS =====
    
    /// <summary>Upload data stream to blob storage</summary>
    Task<StorageResult> UploadAsync(
        Stream data, 
        string path, 
        StorageOptions? options = null, 
        CancellationToken cancellationToken = default);
    
    /// <summary>Upload IFormFile to blob storage</summary>
    Task<StorageResult> UploadFormFileAsync(
        IFormFile file, 
        string? path = null, 
        StorageOptions? options = null, 
        CancellationToken cancellationToken = default);
    
    /// <summary>Download blob as stream</summary>
    Task<Stream> DownloadAsync(
        string path, 
        CancellationToken cancellationToken = default);
    
    /// <summary>Download multiple blobs in parallel</summary>
    Task<Dictionary<string, Stream?>> DownloadBulkAsync(
        IEnumerable<string> paths,
        int maxParallelism = 4,
        CancellationToken cancellationToken = default);
    
    /// <summary>Delete blob from storage</summary>
    Task<bool> DeleteAsync(
        string path, 
        CancellationToken cancellationToken = default);
    
    /// <summary>Check if blob exists</summary>
    Task<bool> ExistsAsync(
        string path, 
        CancellationToken cancellationToken = default);
    
    /// <summary>List blobs with prefix</summary>
    Task<IEnumerable<StorageItem>> ListAsync(
        string prefix, 
        CancellationToken cancellationToken = default);
    
    /// <summary>Generate signed URL for temporary access</summary>
    Task<string> GetSignedUrlAsync(
        string path, 
        TimeSpan expiry, 
        StoragePermission permission = StoragePermission.Read);
    
    /// <summary>Get blob metadata</summary>
    Task<StorageMetadata> GetMetadataAsync(
        string path, 
        CancellationToken cancellationToken = default);
    
    /// <summary>Copy blob to new location</summary>
    Task<bool> CopyAsync(
        string sourcePath, 
        string destinationPath, 
        CancellationToken cancellationToken = default);
    
    /// <summary>Move blob to new location</summary>
    Task<bool> MoveAsync(
        string sourcePath, 
        string destinationPath, 
        CancellationToken cancellationToken = default);
}
```

### Combined Upload + Attachment Tracking (Recommended)

```csharp
// These methods upload to blob storage AND save metadata to Attachments table

/// <summary>Upload single file and create attachment group</summary>
Task<AttachmentGroupResult> UploadAndSaveAttachmentAsync(
    ITenantInfo tenantInfo,
    IFormFile file,
    string? path = null,
    StorageOptions? options = null,
    CancellationToken cancellationToken = default);

/// <summary>Upload file and add to existing group</summary>
Task<AttachmentResult> UploadAndAddToGroupAsync(
    ITenantInfo tenantInfo,
    IFormFile file,
    Guid groupId,
    string? path = null,
    StorageOptions? options = null,
    CancellationToken cancellationToken = default);

/// <summary>Upload multiple files to existing group</summary>
Task<AttachmentGroupResult> UploadAndAddToGroupAsync(
    ITenantInfo tenantInfo,
    List<IFormFile> files,
    Guid groupId,
    string? pathPrefix = null,
    StorageOptions? options = null,
    CancellationToken cancellationToken = default);

/// <summary>Upload multiple files and create new group</summary>
Task<AttachmentGroupResult> UploadAttachmentGroupAsync(
    ITenantInfo tenantInfo,
    List<IFormFile> files,
    string groupName,
    string? pathPrefix = null,
    StorageOptions? options = null,
    CancellationToken cancellationToken = default);

/// <summary>Upload single file as standalone attachment (no group)</summary>
Task<AttachmentResult> UploadAttachmentAsync(
    ITenantInfo tenantInfo,
    IFormFile file,
    string? path = null,
    StorageOptions? options = null,
    CancellationToken cancellationToken = default);

/// <summary>Upload multiple files as standalone attachments (no group)</summary>
Task<List<AttachmentResult>> UploadAttachmentsAsync(
    ITenantInfo tenantInfo,
    List<IFormFile> files,
    string? pathPrefix = null,
    StorageOptions? options = null,
    CancellationToken cancellationToken = default);
```

### StorageOptions

```csharp
public class StorageOptions
{
    /// <summary>Override default container name</summary>
    public string? Container { get; set; }
    
    /// <summary>MIME type (auto-detected if not set)</summary>
    public string? ContentType { get; set; }
    
    /// <summary>Tenant ID (fallback if not in tenantInfo)</summary>
    public string? TenantId { get; set; }
    
    /// <summary>plant location ID</summary>
    public string? PlantLocationId { get; set; }
    
    /// <summary>File category for organization</summary>
    public string? Category { get; set; }
    
    /// <summary>File description</summary>
    public string? Description { get; set; }
    
    /// <summary>Original file name</summary>
    public string? OriginalFileName { get; set; }
    
    /// <summary>Related entity ID (documentId, deviationId, etc.)</summary>
    public string? EntityReference { get; set; }
    
    /// <summary>Custom path prefix for storage organization</summary>
    public string? PathPrefix { get; set; }
    
    /// <summary>Make file publicly accessible</summary>
    public bool? PublicAccess { get; set; }
    
    /// <summary>Maximum storage for group (0 = unlimited)</summary>
    public long? StorageLimit { get; set; }
    
    /// <summary>Custom metadata key-value pairs</summary>
    public IDictionary<string, string>? Metadata { get; set; }
}
```

---

## Complete Examples

### Upload Single File with Attachment Tracking

```csharp
[HttpPost("documents/{documentId}/files")]
public async Task<ActionResult<ValueDataResponse<AttachmentGroupResult>>> UploadDocumentFile(
    Guid documentId,
    IFormFile file,
    CancellationToken cancellationToken)
{
    var tenantInfo = _tenantInfoFactory.Create();
    
    var result = await _cloudStorage.UploadAndSaveAttachmentAsync(
        tenantInfo,
        file,
        path: null,  // Auto-generated
        options: new StorageOptions
        {
            Category = "DocumentFiles",
            EntityReference = documentId.ToString(),
            PathPrefix = $"documents/{documentId}"
        },
        cancellationToken);
    
    if (!result.Success)
        return BadRequest(new ValueDataResponse<AttachmentGroupResult>(result, false, 0, result.ErrorMessage));
    
    return Ok(new ValueDataResponse<AttachmentGroupResult>(result, true, 1, "File uploaded"));
}
```

### Upload Multiple Files to Group

```csharp
[HttpPost("orders/{orderId}/attachments")]
public async Task<ActionResult<ValueDataResponse<AttachmentGroupResult>>> UploadOrderAttachments(
    Guid orderId,
    List<IFormFile> files,
    CancellationToken cancellationToken)
{
    var tenantInfo = _tenantInfoFactory.Create();
    
    var result = await _cloudStorage.UploadAttachmentGroupAsync(
        tenantInfo,
        files,
        groupName: $"Order_{orderId}_Attachments",
        pathPrefix: $"orders/{orderId}",
        options: new StorageOptions
        {
            Category = "OrderAttachments",
            EntityReference = orderId.ToString()
        },
        cancellationToken);
    
    return Ok(new ValueDataResponse<AttachmentGroupResult>(result, result.Success, 
        result.Attachments.Count, result.Success ? "Files uploaded" : result.ErrorMessage));
}
```

### Download File

```csharp
[HttpGet("attachments/{attachmentId}/download")]
public async Task<ActionResult> DownloadAttachment(
    Guid attachmentId,
    CancellationToken cancellationToken)
{
    var tenantInfo = _tenantInfoFactory.Create();
    
    // Get metadata from database
    var attachment = await _attachmentService.GetAttachmentAsync(tenantInfo, attachmentId, cancellationToken);
    
    if (attachment == null || !attachment.Success)
        return NotFound();
    
    // Download from blob storage
    var stream = await _cloudStorage.DownloadAsync(attachment.StoragePath!, cancellationToken);
    
    return File(stream, attachment.MimeType ?? "application/octet-stream", attachment.OriginalName);
}
```

### Get Signed URL for Direct Download

```csharp
[HttpGet("attachments/{attachmentId}/url")]
public async Task<ActionResult<ValueDataResponse<string>>> GetDownloadUrl(
    Guid attachmentId,
    [FromQuery] int expiryMinutes = 60,
    CancellationToken cancellationToken)
{
    var tenantInfo = _tenantInfoFactory.Create();
    
    var attachment = await _attachmentService.GetAttachmentAsync(tenantInfo, attachmentId, cancellationToken);
    
    if (attachment == null || !attachment.Success)
        return NotFound();
    
    var signedUrl = await _cloudStorage.GetSignedUrlAsync(
        attachment.StoragePath!,
        TimeSpan.FromMinutes(expiryMinutes),
        StoragePermission.Read);
    
    return Ok(new ValueDataResponse<string>(signedUrl, true, 1, "URL generated"));
}
```

### Delete File

```csharp
[HttpDelete("attachments/{attachmentId}")]
public async Task<ActionResult<ValueDataResponse<bool>>> DeleteAttachment(
    Guid attachmentId,
    CancellationToken cancellationToken)
{
    var tenantInfo = _tenantInfoFactory.Create();
    
    // Get attachment metadata first
    var attachment = await _attachmentService.GetAttachmentAsync(tenantInfo, attachmentId, cancellationToken);
    
    if (attachment == null || !attachment.Success)
        return NotFound();
    
    // Delete from blob storage
    await _cloudStorage.DeleteAsync(attachment.StoragePath!, cancellationToken);
    
    // Soft delete metadata from database
    await _attachmentService.DeleteAttachmentAsync(tenantInfo, attachmentId, cancellationToken);
    
    return Ok(new ValueDataResponse<bool>(true, true, 1, "Attachment deleted"));
}
```

---

## Anti-Patterns to AVOID

### ❌ WRONG: Passing Connection Strings

```csharp
// ❌ NEVER do this!
var connectionString = _configuration.GetConnectionString("TenantConnection");
await _attachmentService.GetAttachmentAsync(connectionString, attachmentId);
```

### ❌ WRONG: Creating DbContext with Manual Connection

```csharp
// ❌ NEVER do this!
using var context = new TenantDbContext(connectionString);
var attachment = await context.Attachments.FindAsync(attachmentId);
```

### ❌ WRONG: Bypassing ITenantInfoFactory

```csharp
// ❌ NEVER do this!
var tenantInfo = new TenantInfo 
{ 
    TenantId = "123", 
    TenantConnectionString = connectionString  // ❌ Don't set this manually!
};
```

### ✅ CORRECT: Always Use Factory

```csharp
// ✅ ALWAYS do this!
var tenantInfo = _tenantInfoFactory.Create();
await _attachmentService.GetAttachmentAsync(tenantInfo, attachmentId, cancellationToken);
```

---

## Configuration

### appsettings.json

```json
{
  "BlobStorage": {
    "ConnectionString": "DefaultEndpointsProtocol=https;AccountName=...",
    "DefaultContainer": "attachments"
  },
  "ConnectionStrings": {
    "TenantConnection": "..."  // Used by ITenantInfoFactory
  }
}
```

### DI Registration

```csharp
builder.Services.AddQcMetricPlatform(builder.Configuration, platform =>
{
    platform
        // Registers ITenantInfoFactory and IAttachmentService
        .WithBusinessSharedTenantFactory<SharedMetadataDbContext>()
        
        // Registers ICloudStorage (AzureBlobStorage)
        .WithCloudStorage(storage => storage
            .UseAzureBlob()
            .WithDefaultContainer("attachments"))
        
        // Other platform services...
        .WithCaching(cache => cache.UseRedis())
        .WithAuthentication(...)
        .WithObservability();
});
```

---

## Database Schema

The `IAttachmentService` works with these tables in tenant databases:

### Attachments Table

```sql
CREATE TABLE [dbo].[Attachments] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    [GroupId] UNIQUEIDENTIFIER NULL,
    [FileName] NVARCHAR(255) NOT NULL,
    [OriginalName] NVARCHAR(255) NULL,
    [MimeType] NVARCHAR(100) NULL,
    [Url] NVARCHAR(1000) NULL,
    [StoragePath] NVARCHAR(1000) NOT NULL,
    [FileSize] BIGINT NOT NULL DEFAULT 0,
    [ContainerName] NVARCHAR(255) NULL,
    [FileExtension] NVARCHAR(50) NULL,
    [VisibleFlag] BIT NOT NULL DEFAULT 1,
    [ShareFlag] BIT NOT NULL DEFAULT 0,
    [Description] NVARCHAR(MAX) NULL,
    [Metadata] NVARCHAR(MAX) NULL,
    
    -- Tenant/Audit columns
    [TenantId] INT NOT NULL,
    [PlantLocationId] NVARCHAR(50) NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] NVARCHAR(100) NOT NULL,
    [UpdatedAt] DATETIME2 NULL,
    [UpdatedBy] NVARCHAR(100) NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    
    CONSTRAINT [FK_Attachments_AttachmentGroups] 
        FOREIGN KEY ([GroupId]) REFERENCES [AttachmentGroups]([Id])
);
```

### AttachmentGroups Table

```sql
CREATE TABLE [dbo].[AttachmentGroups] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    [Name] NVARCHAR(255) NOT NULL,
    [Category] NVARCHAR(100) NULL,
    [Log] NVARCHAR(MAX) NULL,
    [StorageLimit] BIGINT NOT NULL DEFAULT 0,
    [ReferenceId] NVARCHAR(100) NULL,
    [ReferenceType] NVARCHAR(50) NULL,
    
    -- Tenant/Audit columns
    [TenantId] INT NOT NULL,
    [PlantLocationId] NVARCHAR(50) NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] NVARCHAR(100) NOT NULL,
    [UpdatedAt] DATETIME2 NULL,
    [UpdatedBy] NVARCHAR(100) NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0
);
```

---

## File Path Structure

The `AzureBlobStorage` generates paths in this format:

```
{TenantId}/{PlantLocationId}/{DateFolder}/{UniqueFileName}

Example:
123/loc-001/2024_01_15/08dc1234abcd5678_document.pdf
```

Where:
- `TenantId`: From ITenantInfo
- `PlantLocationId`: From ITenantInfo (or "default")
- `DateFolder`: UTC date in `yyyy_MM_dd` format
- `UniqueFileName`: `{SortableId}_{Max16CharsOriginalName}.{extension}`

This structure:
- Organizes files by tenant and location
- Enables date-based browsing
- Provides sortable unique file names
- Prevents filename collisions

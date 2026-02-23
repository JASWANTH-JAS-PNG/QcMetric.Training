using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QcMetric.Training.Application.Common.Dispatchers;
using QcMetric.Training.Application.Features.TrainingCatalogue.Commands;
using QcMetric.Training.Application.Features.TrainingCatalogue.Queries;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;
using QcMetric.Training.Shared.Response;
using QcMetric.Platform.Security.Context;
using QcMetric.Platform.Core.Abstractions.Cloud;

namespace QcMetric.Training.API.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class TrainingCatalogueController : ControllerBase
{
    private readonly ICommandDispatcher _commandDispatcher;
    private readonly IQueryDispatcher _queryDispatcher;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<TrainingCatalogueController> _logger;
    private readonly ICloudStorage _cloudStorage;
    private readonly long _maxFileSizeBytes;
    private readonly HashSet<string> _allowedExtensions;
    private readonly HashSet<string> _allowedMimeTypes;

    public TrainingCatalogueController(
        ICommandDispatcher commandDispatcher,
        IQueryDispatcher queryDispatcher,
        ITenantContext tenantContext,
        ILogger<TrainingCatalogueController> logger,
        ICloudStorage cloudStorage,
        IConfiguration configuration)
    {
        _commandDispatcher = commandDispatcher;
        _queryDispatcher = queryDispatcher;
        _tenantContext = tenantContext;
        _logger = logger;
        _cloudStorage = cloudStorage;

        _maxFileSizeBytes = configuration.GetValue<long>("BlobStorage:MaxFileSizeBytes", 50 * 1024 * 1024); // 50MB default
        var allowedExtensions = configuration.GetSection("BlobStorage:AllowedExtensions").Get<string[]>() ?? Array.Empty<string>();
        _allowedExtensions = new HashSet<string>(allowedExtensions.Select(e => e.ToLowerInvariant()), StringComparer.OrdinalIgnoreCase);
        var allowedMimeTypes = configuration.GetSection("BlobStorage:AllowedMimeTypes").Get<string[]>() ?? Array.Empty<string>();
        _allowedMimeTypes = new HashSet<string>(allowedMimeTypes.Select(m => m.ToLowerInvariant()), StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Get all training catalogues with pagination and filtering
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedListResponse<TrainingCatalogueDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedListResponse<TrainingCatalogueDto>>> GetAll(
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? status = null,
        [FromQuery] string? category = null,
        [FromQuery] string? trainingType = null,
        [FromQuery] string? deliveryMode = null,
        [FromQuery] bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var pagination = new PaginationParameters
            {
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            var query = new GetAllTrainingCataloguesQuery(
                pagination, searchTerm, status, category, trainingType, deliveryMode, isActive)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving training catalogues");
            return StatusCode(500, PaginatedListResponse<TrainingCatalogueDto>.Failure(
                "An error occurred while retrieving training catalogues"));
        }
    }

    /// <summary>
    /// Get training catalogue by ID (includes prerequisites and materials)
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ValueDataResponse<TrainingCatalogueDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<TrainingCatalogueDto>>> GetById(
        Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = new GetTrainingCatalogueByIdQuery(id)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving training catalogue {Id}", id);
            return StatusCode(500, ValueDataResponse<TrainingCatalogueDto>.Failure(
                "An error occurred while retrieving the training catalogue"));
        }
    }

    /// <summary>
    /// Get training catalogue statistics
    /// </summary>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(ValueDataResponse<TrainingCatalogueStatsDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ValueDataResponse<TrainingCatalogueStatsDto>>> GetStats(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = new GetTrainingCatalogueStatsQuery()
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving training catalogue statistics");
            return StatusCode(500, ValueDataResponse<TrainingCatalogueStatsDto>.Failure(
                "An error occurred while retrieving training catalogue statistics"));
        }
    }

    /// <summary>
    /// Create a new training catalogue
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ValueDataResponse<TrainingCatalogueDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ValueDataResponse<TrainingCatalogueDto>>> Create(
        [FromBody] CreateTrainingCatalogueRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ValueDataResponse<TrainingCatalogueDto>.Failure("Invalid request"));

            var command = new CreateTrainingCatalogueCommand(request)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return CreatedAtAction(nameof(GetById), new { id = result.Result?.Id }, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating training catalogue");
            return StatusCode(500, ValueDataResponse<TrainingCatalogueDto>.Failure(
                "An error occurred while creating the training catalogue"));
        }
    }

    /// <summary>
    /// Update an existing training catalogue
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ValueDataResponse<TrainingCatalogueDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<TrainingCatalogueDto>>> Update(
        Guid id,
        [FromBody] UpdateTrainingCatalogueRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ValueDataResponse<TrainingCatalogueDto>.Failure("Invalid request"));

            var command = new UpdateTrainingCatalogueCommand(id, request)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result.IsSuccess)
            {
                if (result.EndUserMessage?.Contains("not found", StringComparison.OrdinalIgnoreCase) == true)
                    return NotFound(result);
                return BadRequest(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating training catalogue {Id}", id);
            return StatusCode(500, ValueDataResponse<TrainingCatalogueDto>.Failure(
                "An error occurred while updating the training catalogue"));
        }
    }

    /// <summary>
    /// Update training catalogue status
    /// </summary>
    [HttpPatch("{id}/status")]
    [ProducesResponseType(typeof(ValueDataResponse<TrainingCatalogueDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<TrainingCatalogueDto>>> UpdateStatus(
        Guid id,
        [FromBody] UpdateTrainingCatalogueStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ValueDataResponse<TrainingCatalogueDto>.Failure("Invalid request"));

            var command = new UpdateTrainingCatalogueStatusCommand(id, request)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result.IsSuccess)
            {
                if (result.EndUserMessage?.Contains("not found", StringComparison.OrdinalIgnoreCase) == true)
                    return NotFound(result);
                return BadRequest(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating training catalogue status {Id}", id);
            return StatusCode(500, ValueDataResponse<TrainingCatalogueDto>.Failure(
                "An error occurred while updating the training catalogue status"));
        }
    }

    /// <summary>
    /// Delete a training catalogue (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(DataResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DataResponse>> Delete(
        Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var command = new DeleteTrainingCatalogueCommand(id)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting training catalogue {Id}", id);
            return StatusCode(500, new DataResponse
            {
                IsSuccess = false,
                EndUserMessage = "An error occurred while deleting the training catalogue"
            });
        }
    }

    // ========================================================================
    // SIGNATURE UPLOAD ENDPOINT
    // ========================================================================

    /// <summary>
    /// Upload an e-signature image to blob storage (for archiving).
    /// Accepts a single image file (PNG, JPEG). Returns the blob storageUrl
    /// that should be passed inside the status-update request when archiving.
    /// </summary>
    [HttpPost("signature/upload")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(5242880)] // 5 MB limit for signatures
    [RequestFormLimits(MultipartBodyLengthLimit = 5242880)]
    [ProducesResponseType(typeof(ValueDataResponse<TrainingMaterialUploadDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ValueDataResponse<TrainingMaterialUploadDto>>> UploadSignature(
        [FromForm] IFormFile file,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (file == null || file.Length == 0)
                return BadRequest(ValueDataResponse<TrainingMaterialUploadDto>.Failure(
                    "No signature file uploaded"));

            // Only allow image types for signatures
            var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();
            var allowedExts = new HashSet<string> { ".png", ".jpg", ".jpeg", ".webp" };
            if (string.IsNullOrEmpty(ext) || !allowedExts.Contains(ext))
                return BadRequest(ValueDataResponse<TrainingMaterialUploadDto>.Failure(
                    $"Only image files ({string.Join(", ", allowedExts)}) are allowed for signatures"));

            if (file.Length > 5 * 1024 * 1024)
                return BadRequest(ValueDataResponse<TrainingMaterialUploadDto>.Failure(
                    "Signature file must be smaller than 5 MB"));

            // Build blob path: {TenantId}/training-signatures/{yyyy_MM_dd}/{guid}_{filename}
            var tenantId = _tenantContext.TenantId ?? "default";
            var dateFolder = DateTime.UtcNow.ToString("yyyy_MM_dd");
            var fileId = Guid.NewGuid();
            var safeFileName = Path.GetFileName(file.FileName);
            if (safeFileName.Length > 100)
                safeFileName = safeFileName[..50] + Path.GetExtension(safeFileName);
            var storagePath = $"{tenantId}/training-signatures/{dateFolder}/{fileId}_{safeFileName}";

            // Upload to blob storage (same ICloudStorage used by materials)
            await using var stream = file.OpenReadStream();
            await _cloudStorage.UploadAsync(stream, storagePath, cancellationToken: cancellationToken);

            _logger.LogInformation("Uploaded e-signature: {FileName} -> {StoragePath}", file.FileName, storagePath);

            var dto = new TrainingMaterialUploadDto
            {
                Id = fileId,
                FileName = file.FileName,
                FileSize = file.Length,
                FileType = file.ContentType,
                StorageUrl = storagePath,
                Status = "Uploaded"
            };

            return Ok(ValueDataResponse<TrainingMaterialUploadDto>.Success(
                dto, "Signature uploaded successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading e-signature");
            return StatusCode(500, ValueDataResponse<TrainingMaterialUploadDto>.Failure(
                "An error occurred while uploading the signature"));
        }
    }

    // ========================================================================
    // FILE UPLOAD / DOWNLOAD ENDPOINTS
    // ========================================================================

    /// <summary>
    /// Upload training material files to blob storage.
    /// Returns upload metadata (storageUrl, fileName, etc.) for each file.
    /// The returned storageUrl should be passed in the materials array when creating/updating the catalogue.
    /// </summary>
    [HttpPost("materials/upload")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(52428800)] // 50MB limit
    [RequestFormLimits(MultipartBodyLengthLimit = 52428800)]
    [ProducesResponseType(typeof(ValueDataResponse<List<TrainingMaterialUploadDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ValueDataResponse<List<TrainingMaterialUploadDto>>>> UploadMaterials(
        [FromForm] List<IFormFile> files,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (files == null || files.Count == 0)
                return BadRequest(ValueDataResponse<List<TrainingMaterialUploadDto>>.Failure(
                    "No files uploaded"));

            var results = new List<TrainingMaterialUploadDto>();

            foreach (var file in files)
            {
                if (file.Length == 0)
                    continue;

                // Validate file size
                if (file.Length > _maxFileSizeBytes)
                    return BadRequest(ValueDataResponse<List<TrainingMaterialUploadDto>>.Failure(
                        $"File '{file.FileName}' exceeds maximum size of {_maxFileSizeBytes / (1024 * 1024)}MB"));

                // Validate file type
                var validation = ValidateFileType(file);
                if (validation != null)
                    return BadRequest(ValueDataResponse<List<TrainingMaterialUploadDto>>.Failure(validation));

                // Build blob storage path: {TenantId}/training-materials/{yyyy_MM_dd}/{guid}_{filename}
                var tenantId = _tenantContext.TenantId ?? "default";
                var dateFolder = DateTime.UtcNow.ToString("yyyy_MM_dd");
                var fileId = Guid.NewGuid();
                var safeFileName = Path.GetFileName(file.FileName);
                if (safeFileName.Length > 100)
                    safeFileName = safeFileName[..50] + Path.GetExtension(safeFileName);
                var storagePath = $"{tenantId}/training-materials/{dateFolder}/{fileId}_{safeFileName}";

                // Upload to blob storage
                await using var stream = file.OpenReadStream();
                var upload = await _cloudStorage.UploadAsync(stream, storagePath, cancellationToken: cancellationToken);


                //

                _logger.LogInformation("Uploaded training material: {FileName} -> {StoragePath}", file.FileName, storagePath);

                results.Add(new TrainingMaterialUploadDto
                {
                    Id = fileId,
                    FileName = file.FileName,
                    FileSize = file.Length,
                    FileType = file.ContentType,
                    StorageUrl = storagePath,
                    Status = "Uploaded"
                });
            }

            return Ok(ValueDataResponse<List<TrainingMaterialUploadDto>>.Success(
                results, $"{results.Count} file(s) uploaded successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading training materials");
            return StatusCode(500, ValueDataResponse<List<TrainingMaterialUploadDto>>.Failure(
                "An error occurred while uploading files"));
        }
    }

    /// <summary>
    /// Download a training material file by its storage path
    /// </summary>
    [HttpGet("materials/download")]
    [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadMaterial(
        [FromQuery] string storagePath,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrEmpty(storagePath))
                return BadRequest(ValueDataResponse<object>.Failure("Storage path is required"));

            var stream = await _cloudStorage.DownloadAsync(storagePath, cancellationToken);
            var fileName = Path.GetFileName(storagePath);
            // Extract original filename (strip GUID prefix)
            var underscoreIdx = fileName.IndexOf('_');
            if (underscoreIdx > 0 && underscoreIdx < fileName.Length - 1)
                fileName = fileName[(underscoreIdx + 1)..];

            var contentType = GetContentType(fileName);
            return File(stream, contentType, fileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error downloading training material: {StoragePath}", storagePath);
            return NotFound(ValueDataResponse<object>.Failure("File not found or could not be downloaded"));
        }
    }

    /// <summary>
    /// Get a temporary signed URL (SAS) for a training material file
    /// </summary>
    [HttpGet("materials/url")]
    [ProducesResponseType(typeof(ValueDataResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<string>>> GetMaterialUrl(
        [FromQuery] string storagePath,
        [FromQuery] int expiryHours = 1,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrEmpty(storagePath))
                return BadRequest(ValueDataResponse<string>.Failure("Storage path is required"));

            var url = await _cloudStorage.GetSignedUrlAsync(
                storagePath,
                TimeSpan.FromHours(expiryHours));

            return Ok(ValueDataResponse<string>.Success(url, "File URL generated successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating URL for training material: {StoragePath}", storagePath);
            return NotFound(ValueDataResponse<string>.Failure("File not found"));
        }
    }

    /// <summary>
    /// Delete a training material file from blob storage
    /// </summary>
    [HttpDelete("materials/blob")]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ValueDataResponse<bool>>> DeleteMaterialBlob(
        [FromQuery] string storagePath,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrEmpty(storagePath))
                return BadRequest(ValueDataResponse<bool>.Failure("Storage path is required"));

            await _cloudStorage.DeleteAsync(storagePath, cancellationToken);
            return Ok(ValueDataResponse<bool>.Success(true, "File deleted successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting training material blob: {StoragePath}", storagePath);
            return StatusCode(500, ValueDataResponse<bool>.Failure("An error occurred while deleting the file"));
        }
    }

    // ========================================================================
    // PRIVATE HELPERS
    // ========================================================================

    private string? ValidateFileType(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
        var mimeType = file.ContentType?.ToLowerInvariant();

        if (string.IsNullOrEmpty(extension) || (_allowedExtensions.Any() && !_allowedExtensions.Contains(extension)))
        {
            var allowedExts = string.Join(", ", _allowedExtensions.OrderBy(e => e));
            return $"File type '{extension}' is not allowed. Allowed types: {allowedExts}";
        }

        if (!string.IsNullOrEmpty(mimeType) && _allowedMimeTypes.Any() && !_allowedMimeTypes.Contains(mimeType))
        {
            return $"File MIME type '{mimeType}' is not allowed";
        }

        return null;
    }

    private static string GetContentType(string fileName)
    {
        var ext = Path.GetExtension(fileName)?.ToLowerInvariant();
        return ext switch
        {
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".xls" => "application/vnd.ms-excel",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ".ppt" => "application/vnd.ms-powerpoint",
            ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".mp4" => "video/mp4",
            ".mp3" => "audio/mpeg",
            ".zip" => "application/zip",
            ".csv" => "text/csv",
            ".txt" => "text/plain",
            ".json" => "application/json",
            ".xml" => "application/xml",
            _ => "application/octet-stream"
        };
    }
}

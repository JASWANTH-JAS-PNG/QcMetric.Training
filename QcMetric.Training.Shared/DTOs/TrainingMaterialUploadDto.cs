namespace QcMetric.Training.Shared.DTOs;

/// <summary>
/// DTO returned after uploading a training material file to blob storage
/// </summary>
public class TrainingMaterialUploadDto
{
    /// <summary>Unique ID for the uploaded file (can be used as material ID)</summary>
    public Guid Id { get; set; }

    /// <summary>Original file name</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>File size in bytes</summary>
    public long FileSize { get; set; }

    /// <summary>MIME type (e.g., application/pdf)</summary>
    public string? FileType { get; set; }

    /// <summary>Blob storage URL/path</summary>
    public string StorageUrl { get; set; } = string.Empty;

    /// <summary>Upload status</summary>
    public string Status { get; set; } = "Uploaded";
}

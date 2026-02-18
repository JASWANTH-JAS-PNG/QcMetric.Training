using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Training material - file/resource attached to a training catalogue entry
/// </summary>
public class TrainingCatalogueMaterial : BaseEntity<Guid>
{
    /// <summary>FK to parent training</summary>
    public Guid TrainingCatalogueId { get; set; }

    /// <summary>Original file name</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>File size in bytes</summary>
    public long FileSize { get; set; }

    /// <summary>MIME type (e.g., application/pdf)</summary>
    public string? FileType { get; set; }

    /// <summary>Material category: Document, Video, Presentation, etc.</summary>
    public string? MaterialCategory { get; set; }

    /// <summary>Blob storage URL or path</summary>
    public string? StorageUrl { get; set; }

    /// <summary>Upload status: Uploaded, Processing, Failed</summary>
    public string Status { get; set; } = "Uploaded";

    /// <summary>Mandatory or Non-mandatory for trainees</summary>
    public string? MandatoryOption { get; set; }

    /// <summary>Display order among materials</summary>
    public int DisplayOrder { get; set; }

    // Navigation
    public virtual TrainingCatalogue? TrainingCatalogue { get; set; }
}

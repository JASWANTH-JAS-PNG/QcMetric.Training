using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Stores completion evidence for each training record.
/// Supports certificates, file attachments, external proofs, signatures.
/// </summary>
public class TrainingEvidence : BaseEntity<Guid>
{
    /// <summary>FK to UserTrainingRecord</summary>
    public Guid RecordId { get; set; }

    /// <summary>Evidence type: Certificate, ScoreCard, Attachment, ExternalProof, Signature, Photo</summary>
    public string EvidenceType { get; set; } = "Attachment";

    // ===== File Details =====

    /// <summary>Original file name</summary>
    public string? FileName { get; set; }

    /// <summary>Storage path or URL</summary>
    public string? FilePath { get; set; }

    /// <summary>File size in bytes</summary>
    public long? FileSize { get; set; }

    /// <summary>MIME type of the file</summary>
    public string? MimeType { get; set; }

    // ===== Certificate Details =====

    /// <summary>Certificate number</summary>
    public string? CertificateNumber { get; set; }

    /// <summary>Issuing authority/person</summary>
    public string? IssuedBy { get; set; }

    /// <summary>Date certificate was issued</summary>
    public DateTime? IssuedDate { get; set; }

    /// <summary>Certificate expiry date</summary>
    public DateTime? CertificateExpiryDate { get; set; }

    // ===== General =====

    /// <summary>Description of the evidence</summary>
    public string? Description { get; set; }

    /// <summary>Whether the evidence has been verified</summary>
    public bool IsVerified { get; set; }

    /// <summary>User who verified the evidence</summary>
    public string? VerifiedByUserId { get; set; }

    /// <summary>When the evidence was verified</summary>
    public DateTime? VerifiedAt { get; set; }

    // ===== Navigation Properties =====

    /// <summary>The parent training record</summary>
    public UserTrainingRecord? Record { get; set; }
}

namespace QcMetric.Training.Shared.DTOs;

public class ExternalClientMasterDto
{
    public Guid Id { get; set; }
    public string ClientCode { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string? ContactPersonDesignee { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? PhoneCountryCode { get; set; }
    public string Status { get; set; } = "Pending";
    public Guid TenantId { get; set; }
    public Guid? PlantLocationId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

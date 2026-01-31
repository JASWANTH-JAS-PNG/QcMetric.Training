using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

public class ExternalClientMaster : BaseEntity<Guid>
{
    public string ClientCode { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string? ContactPersonDesignee { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? PhoneCountryCode { get; set; }
    public string Status { get; set; } = "Pending";
}

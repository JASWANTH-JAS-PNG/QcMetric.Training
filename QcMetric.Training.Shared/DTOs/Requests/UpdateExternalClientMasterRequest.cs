using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Shared.DTOs.Requests;

public class UpdateExternalClientMasterRequest
{
    [Required]
    public Guid Id { get; set; }
    
    [Required]
    [StringLength(50)]
    public string ClientCode { get; set; } = string.Empty;
    
    [Required]
    [StringLength(200)]
    public string ClientName { get; set; } = string.Empty;
    
    [StringLength(200)]
    public string? ContactPerson { get; set; }
    
    [StringLength(200)]
    public string? ContactPersonDesignee { get; set; }
    
    [Required]
    [EmailAddress]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;
    
    [Phone]
    [StringLength(20)]
    public string? Phone { get; set; }
    
    [StringLength(10)]
    public string? PhoneCountryCode { get; set; }
    
    [Required]
    [StringLength(50)]
    public string Status { get; set; } = "Pending";
}

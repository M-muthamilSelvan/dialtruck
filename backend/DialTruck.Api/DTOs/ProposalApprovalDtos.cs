using System.ComponentModel.DataAnnotations;

namespace DialTruck.Api.DTOs;

public sealed class ProposalApprovalRequest
{
    [StringLength(1000)]
    public string? Comments { get; set; }
}
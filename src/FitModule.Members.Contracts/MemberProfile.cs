namespace FitModule.Members.Contracts;

/// <summary>
/// Member profile dto
/// </summary>
public class MemberProfile
{
    public Guid UserId { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public required string MembershipTier { get; set; }
    public MemberStatus Status { get; set; }
    public bool HasSignedWaiver { get; set; }
}
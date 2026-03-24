namespace FitModule.Members.Contracts;

/// <summary>
/// Member service
/// </summary>
public interface IMemberService
{
    /// <summary>
    /// Check if member is active
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <returns>True if member is active, false otherwise</returns>
    bool IsMemberActive(Guid userId);

    /// <summary>
    /// Get member profile
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <returns>Member profile</returns>
    MemberProfile? GetProfile(Guid userId);

    /// <summary>
    /// Suspend member
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="reason">Reason for suspension</param>
    void SuspendMember(Guid userId, string reason);
}
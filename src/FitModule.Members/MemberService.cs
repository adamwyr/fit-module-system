using System.Collections.Concurrent;
using FitModule.Members.Contracts;

namespace FitModule.Members
{
    public class MemberService : IMemberService
    {
        private readonly ConcurrentDictionary<Guid, MemberProfile> _members = new();

        public MemberService()
        {
            // Seed a test user
            var testUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            _members[testUserId] = new MemberProfile
            {
                UserId = testUserId,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                MembershipTier = "Gold",
                Status = MemberStatus.Active,
                HasSignedWaiver = true
            };
        }

        public bool IsMemberActive(Guid userId)
        {
            if (_members.TryGetValue(userId, out var profile))
            {
                return profile.Status == MemberStatus.Active && profile.HasSignedWaiver;
            }

            return false;
        }

        public MemberProfile? GetProfile(Guid userId)
        {
            _members.TryGetValue(userId, out var profile);
            return profile;
        }

        public void SuspendMember(Guid userId, string reason)
        {
            if (_members.TryGetValue(userId, out var profile))
            {
                profile.Status = MemberStatus.Suspended;
                Console.WriteLine($"[Members] Member {userId} suspended. Reason: {reason}");
            }
        }
    }
}

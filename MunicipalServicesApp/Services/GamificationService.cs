using MunicipalServicesApp.Models;

namespace MunicipalServicesApp.Services
{
    public class GamificationService
    {
        private readonly BadgeLinkedList badges = new();
        public int PointsPerReport = 5;

        public GamificationService()
        {
            // Initialize badges
            badges.Add(new Badge { Key = "first", Title = "First Report", Description = "Submitted your first report", ThresholdPoints = 5 });
            badges.Add(new Badge { Key = "contributor", Title = "Contributor", Description = "Earned 10 points", ThresholdPoints = 10 });
            badges.Add(new Badge { Key = "guardian", Title = "Community Guardian", Description = "Earned 25 points", ThresholdPoints = 25 });
        }

        public int AwardPointsForIssue(Issue issue)
        {
            issue.PointsAwarded = PointsPerReport;
            return PointsPerReport;
        }

        public IEnumerable<Badge> GetAllBadges() => badges.ToEnumerable();

        public IEnumerable<Badge> CheckForNewBadges(User user)
        {
            var awarded = new List<Badge>(); // temporary return value
            foreach (var b in badges.ToEnumerable())
            {
                if (user.TotalPoints >= b.ThresholdPoints && !user.Badges.Contains(b.Key))
                {
                    user.Badges.Add(b.Key);
                    awarded.Add(b);
                }
            }
            return awarded;
        }
    }
}
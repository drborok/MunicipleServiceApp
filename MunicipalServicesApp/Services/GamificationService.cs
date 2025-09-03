using MunicipalServicesApp.Models;

namespace MunicipalServicesApp.Services
{
    public class GamificationService
    {
        private readonly List<Badge> badges = new()
        {
            new Badge {Key = "first", Title = "First Report", Description = "Submitted your first issue report!", ThresholdPoints = 5},
            new Badge {Key = "contributor", Title = "Contributor", Description = "Earned 10 points by reporting issues.", ThresholdPoints = 10},
             new Badge {Key = "guardian", Title = "Communit Guardian", Description = "Earned 25 points by reporting issues.", ThresholdPoints = 25}

        };
        public int PointsPerReport = 5;

        public int AwardPointsForIssue(Issue issue)
        {
            issue.PointsAwarded = PointsPerReport;
            return PointsPerReport;
        }
        public IEnumerable<Badge> GetAllBadges() => badges;

        public IEnumerable<Badge> CheckForNewBadges(User user)
        {
            var awarded = new List<Badge>();
            foreach (var b in badges)
            {
                if(user.TotalPoints >= b.ThresholdPoints && !user.Badges.Contains(b.Key))
                {
                    user.Badges.Add(b.Key);
                    awarded.Add(b);
                }
            }
            return awarded;
        }
    }
}

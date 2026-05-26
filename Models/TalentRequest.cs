using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace vote_and_scout.Models
{
    public class TalentRequest
    {
        public int Id { get; set; }
        
        public string Name { get; set; } = string.Empty;
        public string ArtistName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string CampaignName { get; set; } = string.Empty;
        public string TargetGroup { get; set; } = string.Empty;
        public string BrandAlignment { get; set; } = string.Empty;
        public int Followers { get; set; }
        public double EngagementRate { get; set; }
        public decimal Budget { get; set; }
        public DateTime Deadline { get; set; }
        public int MatchScore { get; set; }
        public int CreativityScore { get; set; }
        public int ReachScore { get; set; }
        public int BrandFitScore { get; set; }

        public int YesVotes { get; set; }
        public int NoVotes { get; set; }
        public int OnHoldVotes { get; set; }

        public bool IsVerified { get; set; }
        public bool IsNew { get; set; }
        public bool IsScouted { get; set; }
        public bool IsOnHold { get; set; }

        public string ImageUrl { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;

        public int TotalVotes => YesVotes + NoVotes + OnHoldVotes;
        
        public double ApprovalPercentage{
            get{
                var decisiveVotes = YesVotes + NoVotes;
                if (decisiveVotes == 0)
                {
                   return 0;
                }
                return System.Math.Round((double)YesVotes / decisiveVotes * 100, 0);
            }
            
        }

        public string BudgetText => $"CHF {Budget:N0}";
        public string FollowersText => Followers >= 1000 ? $"{Followers / 1000}K" : Followers.ToString();
    
        public string DeadlineText => Deadline.ToString("dd MMM");
    }
}

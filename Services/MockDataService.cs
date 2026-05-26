using vote_and_scout.Models;

namespace vote_and_scout.Services
{

    public class MockDataService
    {
        private readonly List<TalentRequest> _talentRequests;

        public MockDataService()
        {
            _talentRequests =
            [
                new TalentRequest
            {
                Id = 1,
                Name = "DJ Nova",
                ArtistName = "DJ Nova",
                Category = "Electronic Music Producer",
                Location = "Zürich",
                CampaignName = "Summer Festival Launch 2026",
                TargetGroup = "18–30",
                BrandAlignment = "Excellent fit for nightlife and Gen-Z campaigns",
                Followers = 24500,
                EngagementRate = 8.5,
                Budget = 15000,
                Deadline = new DateTime(2026, 6, 15),
                MatchScore = 94,
                CreativityScore = 92,
                ReachScore = 88,
                BrandFitScore = 96,
                YesVotes = 18,
                NoVotes = 3,
                OnHoldVotes = 0,
                IsVerified = true,
                IsNew = true,
                IsScouted = true,
                ImageUrl = "dj_nova.png",
                Notes = "Strong visual identity and good fit for festival campaign."
            },
            new TalentRequest
            {
                Id = 2,
                Name = "Kai Streets",
                ArtistName = "Kai Streets",
                Category = "Hip-Hop Artist",
                Location = "Basel",
                CampaignName = "Urban Drop Campaign",
                TargetGroup = "16–25",
                BrandAlignment = "Strong streetwear connection",
                Followers = 18000,
                EngagementRate = 7.4,
                Budget = 8000,
                Deadline = new DateTime(2026, 6, 18),
                MatchScore = 87,
                CreativityScore = 85,
                ReachScore = 80,
                BrandFitScore = 91,
                YesVotes = 14,
                NoVotes = 4,
                OnHoldVotes = 1,
                IsVerified = false,
                IsNew = true,
                IsScouted = false,
                ImageUrl = "kai_streets.png",
                Notes = "Good streetwear match, but budget is smaller."
            },
            new TalentRequest
            {
                Id = 3,
                Name = "Lena Ruiz",
                ArtistName = "Lena Ruiz",
                Category = "Fashion Creator",
                Location = "Genève",
                CampaignName = "Premium Lifestyle Reel",
                TargetGroup = "20–32",
                BrandAlignment = "Good visual quality but weaker campaign energy",
                Followers = 31200,
                EngagementRate = 5.9,
                Budget = 22000,
                Deadline = new DateTime(2026, 6, 20),
                MatchScore = 76,
                CreativityScore = 74,
                ReachScore = 86,
                BrandFitScore = 71,
                YesVotes = 11,
                NoVotes = 7,
                OnHoldVotes = 2,
                IsVerified = true,
                IsNew = false,
                IsScouted = false,
                ImageUrl = "lena_ruiz.png",
                Notes = "High reach, but less edge for Swiss Studios identity."
            }
            ];
        }

        public List<TalentRequest> GetTalentRequests()
        {
            return _talentRequests;
        }

        public TalentRequest? GetTalentRequestById(int id)
        {
            return _talentRequests.FirstOrDefault(talent => talent.Id == id);
        }

        public List<TalentRequest> GetScoutedTalents()
        {
            return _talentRequests
                .Where(talent => talent.IsScouted)
                .ToList();
        }

        public List<TalentRequest> GetPendingTalents()
        {
            return _talentRequests
                .Where(talent => !talent.IsScouted && !talent.IsOnHold)
                .ToList();
        }

        public List<TalentRequest> GetOnHoldTalents()
        {
            return _talentRequests
                .Where(talent => talent.IsOnHold)
                .ToList();
        }

        public void RegisterVote(int talentRequestId, VoteChoice choice)
        {
            var talent = GetTalentRequestById(talentRequestId);

            if (talent == null)
                return;

            switch (choice)
            {
                case VoteChoice.Scout:
                    talent.YesVotes++;
                    talent.IsScouted = true;
                    break;

                case VoteChoice.Pass:
                    talent.NoVotes++;
                    break;

                case VoteChoice.OnHold:
                    talent.OnHoldVotes++;
                    talent.IsOnHold = true;
                    break;
            }
        }
    }
}
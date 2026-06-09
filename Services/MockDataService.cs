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
                Followers = 245000,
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
                IsScouted = false,
                ImageUrl = "https://i.pravatar.cc/500?img=3",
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
                Followers = 180000,
                EngagementRate = 7.4,
                Budget = 8000,
                Deadline = new DateTime(2026, 6, 18),
                MatchScore = 87,
                CreativityScore = 85,
                ReachScore = 80,
                BrandFitScore = 91,
                YesVotes = 12,
                NoVotes = 8,
                OnHoldVotes = 1,
                IsVerified = false,
                IsNew = true,
                IsScouted = false,
                ImageUrl = "https://i.pravatar.cc/500?img=17",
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
                Followers = 312000,
                EngagementRate = 5.9,
                Budget = 22000,
                Deadline = new DateTime(2026, 6, 20),
                MatchScore = 76,
                CreativityScore = 74,
                ReachScore = 86,
                BrandFitScore = 71,
                YesVotes = 8,
                NoVotes = 12,
                OnHoldVotes = 1,
                IsVerified = true,
                IsNew = false,
                IsScouted = false,
                ImageUrl = "https://i.pravatar.cc/500?img=5",
                Notes = "High reach, but less edge for Swiss Studios identity."
            },
            new TalentRequest
            {
                Id = 4,
                Name = "Marco Rossi",
                ArtistName = "Marco Rossi",
                Category = "DJ & Live Producer",
                Location = "Genève",
                CampaignName = "Club Night Series 2026",
                TargetGroup = "21–35",
                BrandAlignment = "Luxury nightlife and premium brand fit",
                Followers = 98000,
                EngagementRate = 6.2,
                Budget = 12000,
                Deadline = new DateTime(2026, 7, 1),
                MatchScore = 81,
                CreativityScore = 78,
                ReachScore = 83,
                BrandFitScore = 82,
                YesVotes = 20,
                NoVotes = 5,
                OnHoldVotes = 1,
                IsVerified = true,
                IsNew = true,
                IsScouted = false,
                ImageUrl = "https://i.pravatar.cc/500?img=11",
                Notes = "Solid live performance reputation in Geneva."
            },
            new TalentRequest
            {
                Id = 5,
                Name = "Sara Kim",
                ArtistName = "Sara Kim",
                Category = "Content Creator",
                Location = "Bern",
                CampaignName = "Lifestyle Brand Collab",
                TargetGroup = "18–28",
                BrandAlignment = "Authentic storytelling for Swiss youth",
                Followers = 67000,
                EngagementRate = 9.1,
                Budget = 5500,
                Deadline = new DateTime(2026, 7, 5),
                MatchScore = 83,
                CreativityScore = 90,
                ReachScore = 72,
                BrandFitScore = 87,
                YesVotes = 7,
                NoVotes = 2,
                OnHoldVotes = 0,
                IsVerified = false,
                IsNew = true,
                IsScouted = false,
                ImageUrl = "https://i.pravatar.cc/500?img=25",
                Notes = "Very high engagement despite smaller audience."
            },
            new TalentRequest
            {
                Id = 6,
                Name = "Alex Brand",
                ArtistName = "Alex Brand",
                Category = "Fitness Influencer",
                Location = "Lausanne",
                CampaignName = "Active Summer Campaign",
                TargetGroup = "22–40",
                BrandAlignment = "Health and performance brand ambassador",
                Followers = 142000,
                EngagementRate = 7.8,
                Budget = 9000,
                Deadline = new DateTime(2026, 7, 10),
                MatchScore = 79,
                CreativityScore = 76,
                ReachScore = 81,
                BrandFitScore = 80,
                YesVotes = 6,
                NoVotes = 14,
                OnHoldVotes = 1,
                IsVerified = true,
                IsNew = false,
                IsScouted = false,
                ImageUrl = "https://i.pravatar.cc/500?img=15",
                Notes = "Balanced audience, strong outdoor content."
            },
            new TalentRequest
            {
                Id = 7,
                Name = "Nina Storm",
                ArtistName = "Nina Storm",
                Category = "Fashion & Lifestyle",
                Location = "Basel",
                CampaignName = "Avant-Garde Fashion Week",
                TargetGroup = "20–35",
                BrandAlignment = "High-fashion editorial alignment",
                Followers = 215000,
                EngagementRate = 6.7,
                Budget = 18500,
                Deadline = new DateTime(2026, 7, 8),
                MatchScore = 88,
                CreativityScore = 93,
                ReachScore = 85,
                BrandFitScore = 89,
                YesVotes = 22,
                NoVotes = 3,
                OnHoldVotes = 1,
                IsVerified = true,
                IsNew = false,
                IsScouted = false,
                ImageUrl = "https://i.pravatar.cc/500?img=47",
                Notes = "Outstanding aesthetic, strong editorial portfolio."
            },
            new TalentRequest
            {
                Id = 8,
                Name = "Tom Blaze",
                ArtistName = "Tom Blaze",
                Category = "Gaming & Esports",
                Location = "Zürich",
                CampaignName = "Digital Arena Sponsorship",
                TargetGroup = "14–24",
                BrandAlignment = "Tech and gaming brand crossover",
                Followers = 390000,
                EngagementRate = 5.3,
                Budget = 11000,
                Deadline = new DateTime(2026, 7, 20),
                MatchScore = 72,
                CreativityScore = 68,
                ReachScore = 95,
                BrandFitScore = 66,
                YesVotes = 9,
                NoVotes = 11,
                OnHoldVotes = 2,
                IsVerified = true,
                IsNew = false,
                IsScouted = false,
                ImageUrl = "https://i.pravatar.cc/500?img=20",
                Notes = "Massive reach but brand fit needs discussion."
            },
            new TalentRequest
            {
                Id = 9,
                Name = "Mia Chen",
                ArtistName = "Mia Chen",
                Category = "Travel Blogger",
                Location = "Lugano",
                CampaignName = "Swiss Destinations 2026",
                TargetGroup = "25–45",
                BrandAlignment = "Tourism and premium travel lifestyle",
                Followers = 88000,
                EngagementRate = 8.0,
                Budget = 7500,
                Deadline = new DateTime(2026, 7, 15),
                MatchScore = 85,
                CreativityScore = 82,
                ReachScore = 78,
                BrandFitScore = 91,
                YesVotes = 16,
                NoVotes = 4,
                OnHoldVotes = 1,
                IsVerified = false,
                IsNew = true,
                IsScouted = false,
                ImageUrl = "https://i.pravatar.cc/500?img=33",
                Notes = "Perfect for Swiss tourism cross-promotion."
            },
            new TalentRequest
            {
                Id = 10,
                Name = "Lars Beat",
                ArtistName = "Lars Beat",
                Category = "Music Producer",
                Location = "Winterthur",
                CampaignName = "Studio Sessions 2026",
                TargetGroup = "18–30",
                BrandAlignment = "Independent music and creative tools",
                Followers = 54000,
                EngagementRate = 10.2,
                Budget = 6000,
                Deadline = new DateTime(2026, 8, 1),
                MatchScore = 80,
                CreativityScore = 95,
                ReachScore = 65,
                BrandFitScore = 84,
                YesVotes = 5,
                NoVotes = 2,
                OnHoldVotes = 0,
                IsVerified = false,
                IsNew = true,
                IsScouted = false,
                ImageUrl = "https://i.pravatar.cc/500?img=44",
                Notes = "Exceptionally creative, niche but highly engaged audience."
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

using System;
using System.Collections.Generic;
using System.Text;

namespace vote_and_scout.Models
{
    public class TeamVote
    {
        public string UserName { get; set; } = string.Empty;
        public VoteChoice Choice { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime VotedAt { get; set; } = DateTime.Now;
    }
}

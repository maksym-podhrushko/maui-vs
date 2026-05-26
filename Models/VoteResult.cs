using System;
using System.Collections.Generic;
using System.Text;

namespace vote_and_scout.Models
{
    public enum VoteChoice
    {
        Pass,
        Scout,
        OnHold
    }
    public class VoteResult
    {
        public int TalentRequestId { get; set; }
        public VoteChoice Choice { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Comment { get; set; } = string.Empty;

    }
}

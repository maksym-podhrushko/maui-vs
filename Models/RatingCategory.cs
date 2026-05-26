using System;
using System.Collections.Generic;
using System.Text;

namespace vote_and_scout.Models
{
    public class RatingCategory
    {
        public string Name { get; set; } = string.Empty;
        public int Score { get; set; }

        public double ProgressValue => Score / 100.0;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace FavoriteSeasonVotingSystem
{
    public class VotingService
    {
        private readonly VotingDbContext db;
        private readonly VotingRule votingRule;

        public VotingService(VotingDbContext context, VotingRule rule)
        {
            db = context;
            votingRule = rule;
        }

        public void InitializeDatabase()
        {
            db.Database.EnsureCreated();
        }

        public void SubmitVote(Season season)
        {
            Vote newVote = new Vote(season);
            db.Votes.Add(newVote);
            db.SaveChanges();
        }

        public Dictionary<Season, int> GetVoteCounts()
        {
            var votes = db.Votes.ToList();
            Dictionary<Season, int> counts = new Dictionary<Season, int>();

            foreach (Season season in Enum.GetValues<Season>())
            {
                counts[season] = votes.Count(v => v.Season == season);
            }

            return counts;
        }

        public List<Vote> GetVoteHistory()
        {
            return db.Votes.OrderBy(v => v.Id).ToList();
        }

        public string GetWinner()
        {
            return votingRule.GetWinnerMessage(GetVoteCounts());
        }

        public void ResetVotes()
        {
            db.Votes.RemoveRange(db.Votes);
            db.SaveChanges();
        }
    }
}

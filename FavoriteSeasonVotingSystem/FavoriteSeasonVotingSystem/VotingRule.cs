using System.Collections.Generic;
using System.Linq;

namespace FavoriteSeasonVotingSystem
{
    public abstract class VotingRule
    {
        public abstract string GetWinnerMessage(
            Dictionary<Season, int> voteCounts);
    }

    public class HighestVoteRule : VotingRule
    {
        public override string GetWinnerMessage(
            Dictionary<Season, int> voteCounts)
        {
            int highestVotes = voteCounts.Values.Max();

            if (highestVotes == 0)
            {
                return "No votes have been submitted yet.";
            }

            var winners = voteCounts
                .Where(v => v.Value == highestVotes)
                .Select(v => v.Key.ToString())
                .ToList();

            if (winners.Count > 1)
            {
                return "It's a tie between: " +
                    string.Join(", ", winners);
            }

            return "Current Favorite: " + winners[0];
        }
    }
}

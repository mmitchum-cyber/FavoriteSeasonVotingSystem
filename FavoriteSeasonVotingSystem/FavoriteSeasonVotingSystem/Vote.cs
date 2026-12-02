using System;

namespace FavoriteSeasonVotingSystem
{
    public class Vote
    {
        public int Id { get; private set; }
        public Season Season { get; private set; }
        public DateTime VotedAt { get; private set; }

        private Vote()
        {
        }

        public Vote(Season season)
        {
            Season = season;
            VotedAt = DateTime.Now;
        }
    }
}
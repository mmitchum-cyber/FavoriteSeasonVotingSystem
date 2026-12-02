
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace FavoriteSeasonVotingSystem
{
    public partial class Form1 : Form
    {
        private readonly VotingService votingService;

        public Form1(VotingService service)
        {
            InitializeComponent();

            votingService = service;

            // Connect the buttons to their methods.
            btnSubmit.Click += btnSubmit_Click;
            btnReset.Click += btnReset_Click;

            UpdateResults();
        }

        // Determine which season the user selected.
        private Season? GetSelectedSeason()
        {
            if (rdoSpring.Checked) return Season.Spring;
            if (rdoSummer.Checked) return Season.Summer;
            if (rdoFall.Checked) return Season.Fall;
            if (rdoWinter.Checked) return Season.Winter;

            return null;
        }

        // Submit the selected vote.
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            Season? selectedSeason = GetSelectedSeason();

            if (selectedSeason == null)
            {
                MessageBox.Show("Please select a season before voting.");
                return;
            }

            try
            {
                votingService.SubmitVote(selectedSeason.Value);

                UpdateResults();

                MessageBox.Show("Your vote was recorded!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to save your vote: " + ex.Message);
            }
        }

        // Refresh the voting results and history.
        private void UpdateResults()
        {
            var counts = votingService.GetVoteCounts();
            int totalVotes = counts.Values.Sum();

            lblSpringVotes.Text = GetVoteText(
                Season.Spring, counts, totalVotes);

            lblSummerVotes.Text = GetVoteText(
                Season.Summer, counts, totalVotes);

            lblFallVotes.Text = GetVoteText(
                Season.Fall, counts, totalVotes);

            lblWinterVotes.Text = GetVoteText(
                Season.Winter, counts, totalVotes);

            lblTotalVotes.Text = "Total Votes: " + totalVotes;

            lblWinner.Text = votingService.GetWinner();

            lstVoteHistory.Items.Clear();

            foreach (Vote vote in votingService.GetVoteHistory())
            {
                lstVoteHistory.Items.Add(
                    vote.Season + " - " + vote.VotedAt.ToString("g"));
            }
        }

        // Calculate each season's vote count and percentage.
        private string GetVoteText(
            Season season,
            Dictionary<Season, int> counts,
            int totalVotes)
        {
            int votes = counts[season];

            double percentage = totalVotes == 0
                ? 0
                : (double)votes / totalVotes * 100;

            return season + ": " + votes +
                " votes (" + percentage.ToString("0.#") + "%)";
        }

        // Confirm and clear all voting records.
        private void btnReset_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete all voting records?",
                "Reset Votes",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    votingService.ResetVotes();

                    rdoSpring.Checked = false;
                    rdoSummer.Checked = false;
                    rdoFall.Checked = false;
                    rdoWinter.Checked = false;

                    UpdateResults();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to reset votes: " + ex.Message);
                }
            }
        }
    }
}


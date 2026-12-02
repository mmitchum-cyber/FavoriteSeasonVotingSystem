namespace FavoriteSeasonVotingSystem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            grpSeasons = new GroupBox();
            rdoWinter = new RadioButton();
            rdoSpring = new RadioButton();
            rdoFall = new RadioButton();
            rdoSummer = new RadioButton();
            btnSubmit = new Button();
            btnReset = new Button();
            lblSpringVotes = new Label();
            lblSummerVotes = new Label();
            lblFallVotes = new Label();
            lblWinterVotes = new Label();
            lblTotalVotes = new Label();
            lblWinner = new Label();
            lblHistoryTitle = new Label();
            lstVoteHistory = new ListBox();
            grpSeasons.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(120, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(159, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Favorite Season Voting";
            // 
            // grpSeasons
            // 
            grpSeasons.Controls.Add(rdoWinter);
            grpSeasons.Controls.Add(rdoSpring);
            grpSeasons.Controls.Add(rdoFall);
            grpSeasons.Controls.Add(rdoSummer);
            grpSeasons.Controls.Add(btnSubmit);
            grpSeasons.Controls.Add(btnReset);
            grpSeasons.Location = new Point(38, 62);
            grpSeasons.Name = "grpSeasons";
            grpSeasons.Size = new Size(360, 174);
            grpSeasons.TabIndex = 1;
            grpSeasons.TabStop = false;
            grpSeasons.Text = "Choose Your Favorite Season";
            // 
            // rdoWinter
            // 
            rdoWinter.AutoSize = true;
            rdoWinter.Location = new Point(221, 90);
            rdoWinter.Name = "rdoWinter";
            rdoWinter.Size = new Size(74, 24);
            rdoWinter.TabIndex = 5;
            rdoWinter.TabStop = true;
            rdoWinter.Text = "Winter";
            rdoWinter.UseVisualStyleBackColor = true;
            // 
            // rdoSpring
            // 
            rdoSpring.AutoSize = true;
            rdoSpring.Location = new Point(6, 38);
            rdoSpring.Name = "rdoSpring";
            rdoSpring.Size = new Size(73, 24);
            rdoSpring.TabIndex = 2;
            rdoSpring.TabStop = true;
            rdoSpring.Text = "Spring";
            rdoSpring.UseVisualStyleBackColor = true;
            // 
            // rdoFall
            // 
            rdoFall.AutoSize = true;
            rdoFall.Location = new Point(6, 90);
            rdoFall.Name = "rdoFall";
            rdoFall.Size = new Size(52, 24);
            rdoFall.TabIndex = 4;
            rdoFall.TabStop = true;
            rdoFall.Text = "Fall";
            rdoFall.UseVisualStyleBackColor = true;
            // 
            // rdoSummer
            // 
            rdoSummer.AutoSize = true;
            rdoSummer.Location = new Point(221, 38);
            rdoSummer.Name = "rdoSummer";
            rdoSummer.Size = new Size(85, 24);
            rdoSummer.TabIndex = 3;
            rdoSummer.TabStop = true;
            rdoSummer.Text = "Summer";
            rdoSummer.UseVisualStyleBackColor = true;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(6, 135);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(112, 29);
            btnSubmit.TabIndex = 6;
            btnSubmit.Text = "Submit Vote";
            btnSubmit.UseVisualStyleBackColor = true;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(221, 135);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(94, 29);
            btnReset.TabIndex = 7;
            btnReset.Text = "Reset Vote";
            btnReset.UseVisualStyleBackColor = true;
            // 
            // lblSpringVotes
            // 
            lblSpringVotes.AutoSize = true;
            lblSpringVotes.Location = new Point(38, 239);
            lblSpringVotes.Name = "lblSpringVotes";
            lblSpringVotes.Size = new Size(107, 20);
            lblSpringVotes.TabIndex = 8;
            lblSpringVotes.Text = "Spring: 0 Votes";
            // 
            // lblSummerVotes
            // 
            lblSummerVotes.AutoSize = true;
            lblSummerVotes.Location = new Point(38, 269);
            lblSummerVotes.Name = "lblSummerVotes";
            lblSummerVotes.Size = new Size(119, 20);
            lblSummerVotes.TabIndex = 9;
            lblSummerVotes.Text = "Summer: 0 Votes";
            // 
            // lblFallVotes
            // 
            lblFallVotes.AutoSize = true;
            lblFallVotes.Location = new Point(38, 299);
            lblFallVotes.Name = "lblFallVotes";
            lblFallVotes.Size = new Size(86, 20);
            lblFallVotes.TabIndex = 10;
            lblFallVotes.Text = "Fall: 0 Votes";
            // 
            // lblWinterVotes
            // 
            lblWinterVotes.AutoSize = true;
            lblWinterVotes.Location = new Point(38, 333);
            lblWinterVotes.Name = "lblWinterVotes";
            lblWinterVotes.Size = new Size(108, 20);
            lblWinterVotes.TabIndex = 11;
            lblWinterVotes.Text = "Winter: 0 Votes";
            // 
            // lblTotalVotes
            // 
            lblTotalVotes.AutoSize = true;
            lblTotalVotes.Location = new Point(38, 369);
            lblTotalVotes.Name = "lblTotalVotes";
            lblTotalVotes.Size = new Size(137, 20);
            lblTotalVotes.TabIndex = 12;
            lblTotalVotes.Text = "Total Votes: 0 Votes";
            // 
            // lblWinner
            // 
            lblWinner.AutoSize = true;
            lblWinner.Location = new Point(38, 415);
            lblWinner.Name = "lblWinner";
            lblWinner.Size = new Size(241, 20);
            lblWinner.TabIndex = 13;
            lblWinner.Text = "No Votes Have Been Submitted Yet";
            // 
            // lblHistoryTitle
            // 
            lblHistoryTitle.AutoSize = true;
            lblHistoryTitle.Location = new Point(763, 22);
            lblHistoryTitle.Name = "lblHistoryTitle";
            lblHistoryTitle.Size = new Size(103, 20);
            lblHistoryTitle.TabIndex = 14;
            lblHistoryTitle.Text = "Voting History";
            // 
            // lstVoteHistory
            // 
            lstVoteHistory.FormattingEnabled = true;
            lstVoteHistory.Location = new Point(611, 72);
            lstVoteHistory.Name = "lstVoteHistory";
            lstVoteHistory.Size = new Size(417, 164);
            lstVoteHistory.TabIndex = 16;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1071, 588);
            Controls.Add(lstVoteHistory);
            Controls.Add(lblHistoryTitle);
            Controls.Add(lblWinner);
            Controls.Add(lblTotalVotes);
            Controls.Add(lblWinterVotes);
            Controls.Add(lblFallVotes);
            Controls.Add(lblSummerVotes);
            Controls.Add(lblSpringVotes);
            Controls.Add(grpSeasons);
            Controls.Add(lblTitle);
            Name = "Form1";
            Text = "Form1";
            grpSeasons.ResumeLayout(false);
            grpSeasons.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private GroupBox grpSeasons;
        private RadioButton rdoSpring;
        private RadioButton rdoSummer;
        private RadioButton rdoFall;
        private RadioButton rdoWinter;
        private Button btnSubmit;
        private Button btnReset;
        private Label lblSpringVotes;
        private Label lblSummerVotes;
        private Label lblFallVotes;
        private Label lblWinterVotes;
        private Label lblTotalVotes;
        private Label lblWinner;
        private Label lblHistoryTitle;
        private ListBox lstVoteHistory;
    }
}

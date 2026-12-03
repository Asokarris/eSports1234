namespace eSports.UserControls
{
    partial class TournamentTeamsShowcase
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTournament = new System.Windows.Forms.Label();
            this.cbbTournament = new System.Windows.Forms.ComboBox();
            this.flpTeams = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // lblTournament
            // 
            this.lblTournament.AutoSize = true;
            this.lblTournament.Location = new System.Drawing.Point(12, 14);
            this.lblTournament.Name = "lblTournament";
            this.lblTournament.Size = new System.Drawing.Size(64, 13);
            this.lblTournament.TabIndex = 0;
            this.lblTournament.Text = "Tournament:";
            // 
            // cbbTournament
            // 
            this.cbbTournament.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTournament.FormattingEnabled = true;
            this.cbbTournament.Location = new System.Drawing.Point(86, 10);
            this.cbbTournament.Name = "cbbTournament";
            this.cbbTournament.Size = new System.Drawing.Size(280, 21);
            this.cbbTournament.TabIndex = 1;
            // 
            // flpTeams
            // 
            this.flpTeams.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpTeams.AutoScroll = true;
            this.flpTeams.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpTeams.Location = new System.Drawing.Point(8, 42);
            this.flpTeams.Name = "flpTeams";
            this.flpTeams.Size = new System.Drawing.Size(800, 480);
            this.flpTeams.TabIndex = 2;
            this.flpTeams.WrapContents = false;
            // 
            // TournamentTeamsShowcase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.flpTeams);
            this.Controls.Add(this.cbbTournament);
            this.Controls.Add(this.lblTournament);
            this.Name = "TournamentTeamsShowcase";
            this.Size = new System.Drawing.Size(816, 530);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTournament;
        private System.Windows.Forms.ComboBox cbbTournament;
        private System.Windows.Forms.FlowLayoutPanel flpTeams;
    }
}

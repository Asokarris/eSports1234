namespace eSports
{
    partial class FormDeletePlayer
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblChampionship = new System.Windows.Forms.Label();
            this.lblTournament = new System.Windows.Forms.Label();
            this.lblTeam = new System.Windows.Forms.Label();
            this.lblPlayer = new System.Windows.Forms.Label();
            this.cbbChampionship = new System.Windows.Forms.ComboBox();
            this.cbbTournament = new System.Windows.Forms.ComboBox();
            this.cbbTeam = new System.Windows.Forms.ComboBox();
            this.cbbPlayer = new System.Windows.Forms.ComboBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.lblChampionship.AutoSize = true;
            this.lblChampionship.Location = new System.Drawing.Point(12, 19);
            this.lblChampionship.Name = "lblChampionship";
            this.lblChampionship.Size = new System.Drawing.Size(76, 13);
            this.lblChampionship.Text = "Championship:";
            this.lblTournament.AutoSize = true;
            this.lblTournament.Location = new System.Drawing.Point(12, 57);
            this.lblTournament.Name = "lblTournament";
            this.lblTournament.Size = new System.Drawing.Size(67, 13);
            this.lblTournament.Text = "Tournament:";
            this.lblTeam.AutoSize = true;
            this.lblTeam.Location = new System.Drawing.Point(12, 95);
            this.lblTeam.Name = "lblTeam";
            this.lblTeam.Size = new System.Drawing.Size(37, 13);
            this.lblTeam.Text = "Team:";
            this.lblPlayer.AutoSize = true;
            this.lblPlayer.Location = new System.Drawing.Point(12, 133);
            this.lblPlayer.Name = "lblPlayer";
            this.lblPlayer.Size = new System.Drawing.Size(39, 13);
            this.lblPlayer.Text = "Player:";
            this.cbbChampionship.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbChampionship.FormattingEnabled = true;
            this.cbbChampionship.Location = new System.Drawing.Point(140, 16);
            this.cbbChampionship.Name = "cbbChampionship";
            this.cbbChampionship.Size = new System.Drawing.Size(255, 21);
            this.cbbTournament.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTournament.Enabled = false;
            this.cbbTournament.FormattingEnabled = true;
            this.cbbTournament.Location = new System.Drawing.Point(140, 54);
            this.cbbTournament.Name = "cbbTournament";
            this.cbbTournament.Size = new System.Drawing.Size(255, 21);
            this.cbbTeam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTeam.Enabled = false;
            this.cbbTeam.FormattingEnabled = true;
            this.cbbTeam.Location = new System.Drawing.Point(140, 92);
            this.cbbTeam.Name = "cbbTeam";
            this.cbbTeam.Size = new System.Drawing.Size(255, 21);
            this.cbbPlayer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbPlayer.Enabled = false;
            this.cbbPlayer.FormattingEnabled = true;
            this.cbbPlayer.Location = new System.Drawing.Point(140, 130);
            this.cbbPlayer.Name = "cbbPlayer";
            this.cbbPlayer.Size = new System.Drawing.Size(255, 21);
            this.btnDelete.Enabled = false;
            this.btnDelete.Location = new System.Drawing.Point(239, 170);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 25);
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnCancel.Location = new System.Drawing.Point(320, 170);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 25);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(410, 211);
            this.Controls.Add(this.lblChampionship);
            this.Controls.Add(this.cbbChampionship);
            this.Controls.Add(this.lblTournament);
            this.Controls.Add(this.cbbTournament);
            this.Controls.Add(this.lblTeam);
            this.Controls.Add(this.cbbTeam);
            this.Controls.Add(this.lblPlayer);
            this.Controls.Add(this.cbbPlayer);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormDeletePlayer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Delete Player";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblChampionship;
        private System.Windows.Forms.Label lblTournament;
        private System.Windows.Forms.Label lblTeam;
        private System.Windows.Forms.Label lblPlayer;
        private System.Windows.Forms.ComboBox cbbChampionship;
        private System.Windows.Forms.ComboBox cbbTournament;
        private System.Windows.Forms.ComboBox cbbTeam;
        private System.Windows.Forms.ComboBox cbbPlayer;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnCancel;
    }
}

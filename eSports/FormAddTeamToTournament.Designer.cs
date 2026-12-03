namespace eSports
{
    partial class FormAddTeamToTournament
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
            this.cbbChampionship = new System.Windows.Forms.ComboBox();
            this.cbbTournament = new System.Windows.Forms.ComboBox();
            this.cbbTeam = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblChampionship
            // 
            this.lblChampionship.AutoSize = true;
            this.lblChampionship.Location = new System.Drawing.Point(12, 19);
            this.lblChampionship.Name = "lblChampionship";
            this.lblChampionship.Size = new System.Drawing.Size(76, 13);
            this.lblChampionship.Text = "Championship:";
            // 
            // lblTournament
            // 
            this.lblTournament.AutoSize = true;
            this.lblTournament.Location = new System.Drawing.Point(12, 57);
            this.lblTournament.Name = "lblTournament";
            this.lblTournament.Size = new System.Drawing.Size(67, 13);
            this.lblTournament.Text = "Tournament:";
            // 
            // lblTeam
            // 
            this.lblTeam.AutoSize = true;
            this.lblTeam.Location = new System.Drawing.Point(12, 95);
            this.lblTeam.Name = "lblTeam";
            this.lblTeam.Size = new System.Drawing.Size(37, 13);
            this.lblTeam.Text = "Team:";
            // 
            // cbbChampionship
            // 
            this.cbbChampionship.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbChampionship.FormattingEnabled = true;
            this.cbbChampionship.Location = new System.Drawing.Point(140, 16);
            this.cbbChampionship.Name = "cbbChampionship";
            this.cbbChampionship.Size = new System.Drawing.Size(255, 21);
            // 
            // cbbTournament
            // 
            this.cbbTournament.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTournament.Enabled = false;
            this.cbbTournament.FormattingEnabled = true;
            this.cbbTournament.Location = new System.Drawing.Point(140, 54);
            this.cbbTournament.Name = "cbbTournament";
            this.cbbTournament.Size = new System.Drawing.Size(255, 21);
            // 
            // cbbTeam
            // 
            this.cbbTeam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTeam.Enabled = false;
            this.cbbTeam.FormattingEnabled = true;
            this.cbbTeam.Location = new System.Drawing.Point(140, 92);
            this.cbbTeam.Name = "cbbTeam";
            this.cbbTeam.Size = new System.Drawing.Size(255, 21);
            // 
            // btnAdd
            // 
            this.btnAdd.Enabled = false;
            this.btnAdd.Location = new System.Drawing.Point(239, 133);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 25);
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(320, 133);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 25);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // FormAddTeamToTournament
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(410, 174);
            this.Controls.Add(this.lblChampionship);
            this.Controls.Add(this.cbbChampionship);
            this.Controls.Add(this.lblTournament);
            this.Controls.Add(this.cbbTournament);
            this.Controls.Add(this.lblTeam);
            this.Controls.Add(this.cbbTeam);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormAddTeamToTournament";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Team To Tournament";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblChampionship;
        private System.Windows.Forms.Label lblTournament;
        private System.Windows.Forms.Label lblTeam;
        private System.Windows.Forms.ComboBox cbbChampionship;
        private System.Windows.Forms.ComboBox cbbTournament;
        private System.Windows.Forms.ComboBox cbbTeam;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnCancel;
    }
}

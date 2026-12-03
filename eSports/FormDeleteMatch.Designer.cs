namespace eSports
{
    partial class FormDeleteMatch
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
            this.lblMatch = new System.Windows.Forms.Label();
            this.cbbChampionship = new System.Windows.Forms.ComboBox();
            this.cbbTournament = new System.Windows.Forms.ComboBox();
            this.cbbMatch = new System.Windows.Forms.ComboBox();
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
            this.lblMatch.AutoSize = true;
            this.lblMatch.Location = new System.Drawing.Point(12, 95);
            this.lblMatch.Name = "lblMatch";
            this.lblMatch.Size = new System.Drawing.Size(42, 13);
            this.lblMatch.Text = "Match:";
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
            this.cbbMatch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbMatch.Enabled = false;
            this.cbbMatch.FormattingEnabled = true;
            this.cbbMatch.Location = new System.Drawing.Point(140, 92);
            this.cbbMatch.Name = "cbbMatch";
            this.cbbMatch.Size = new System.Drawing.Size(255, 21);
            this.btnDelete.Enabled = false;
            this.btnDelete.Location = new System.Drawing.Point(239, 132);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 25);
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnCancel.Location = new System.Drawing.Point(320, 132);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 25);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(410, 173);
            this.Controls.Add(this.lblChampionship);
            this.Controls.Add(this.cbbChampionship);
            this.Controls.Add(this.lblTournament);
            this.Controls.Add(this.cbbTournament);
            this.Controls.Add(this.lblMatch);
            this.Controls.Add(this.cbbMatch);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormDeleteMatch";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Delete Match";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblChampionship;
        private System.Windows.Forms.Label lblTournament;
        private System.Windows.Forms.Label lblMatch;
        private System.Windows.Forms.ComboBox cbbChampionship;
        private System.Windows.Forms.ComboBox cbbTournament;
        private System.Windows.Forms.ComboBox cbbMatch;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnCancel;
    }
}

namespace eSports
{
    partial class FormAddPlayerToTeam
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
            this.cbbChampionship = new System.Windows.Forms.ComboBox();
            this.lblChampionships = new System.Windows.Forms.Label();
            this.lblTournament = new System.Windows.Forms.Label();
            this.cbbTournament = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbbTeam = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbbPlayer = new System.Windows.Forms.ComboBox();
            this.ibtnCancel = new FontAwesome.Sharp.IconButton();
            this.ibtnAdd = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // cbbChampionship
            // 
            this.cbbChampionship.FormattingEnabled = true;
            this.cbbChampionship.Location = new System.Drawing.Point(154, 16);
            this.cbbChampionship.Name = "cbbChampionship";
            this.cbbChampionship.Size = new System.Drawing.Size(215, 21);
            this.cbbChampionship.TabIndex = 0;
            this.cbbChampionship.SelectedIndexChanged += new System.EventHandler(this.cbbChampionship_SelectedIndexChanged);
            // 
            // lblChampionships
            // 
            this.lblChampionships.AutoSize = true;
            this.lblChampionships.Location = new System.Drawing.Point(12, 19);
            this.lblChampionships.Name = "lblChampionships";
            this.lblChampionships.Size = new System.Drawing.Size(76, 13);
            this.lblChampionships.TabIndex = 1;
            this.lblChampionships.Text = "Championship:";
            // 
            // lblTournament
            // 
            this.lblTournament.AutoSize = true;
            this.lblTournament.Location = new System.Drawing.Point(12, 59);
            this.lblTournament.Name = "lblTournament";
            this.lblTournament.Size = new System.Drawing.Size(67, 13);
            this.lblTournament.TabIndex = 2;
            this.lblTournament.Text = "Tournament:";
            // 
            // cbbTournament
            // 
            this.cbbTournament.FormattingEnabled = true;
            this.cbbTournament.Location = new System.Drawing.Point(154, 56);
            this.cbbTournament.Name = "cbbTournament";
            this.cbbTournament.Size = new System.Drawing.Size(215, 21);
            this.cbbTournament.TabIndex = 3;
            this.cbbTournament.SelectedIndexChanged += new System.EventHandler(this.cbbTournament_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 96);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Team:";
            // 
            // cbbTeam
            // 
            this.cbbTeam.FormattingEnabled = true;
            this.cbbTeam.Location = new System.Drawing.Point(154, 90);
            this.cbbTeam.Name = "cbbTeam";
            this.cbbTeam.Size = new System.Drawing.Size(215, 21);
            this.cbbTeam.TabIndex = 5;
            this.cbbTeam.SelectedIndexChanged += new System.EventHandler(this.cbbTeam_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 138);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Player:";
            // 
            // cbbPlayer
            // 
            this.cbbPlayer.FormattingEnabled = true;
            this.cbbPlayer.Location = new System.Drawing.Point(154, 132);
            this.cbbPlayer.Name = "cbbPlayer";
            this.cbbPlayer.Size = new System.Drawing.Size(215, 21);
            this.cbbPlayer.TabIndex = 7;
            this.cbbPlayer.SelectedIndexChanged += new System.EventHandler(this.cbbPlayer_SelectedIndexChanged);
            // 
            // ibtnCancel
            // 
            this.ibtnCancel.IconChar = FontAwesome.Sharp.IconChar.None;
            this.ibtnCancel.IconColor = System.Drawing.Color.Black;
            this.ibtnCancel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibtnCancel.Location = new System.Drawing.Point(294, 159);
            this.ibtnCancel.Name = "ibtnCancel";
            this.ibtnCancel.Size = new System.Drawing.Size(75, 23);
            this.ibtnCancel.TabIndex = 8;
            this.ibtnCancel.Text = "Cancel";
            this.ibtnCancel.UseVisualStyleBackColor = true;
            this.ibtnCancel.Click += new System.EventHandler(this.ibtnCancel_Click);
            // 
            // ibtnAdd
            // 
            this.ibtnAdd.IconChar = FontAwesome.Sharp.IconChar.None;
            this.ibtnAdd.IconColor = System.Drawing.Color.Black;
            this.ibtnAdd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibtnAdd.Location = new System.Drawing.Point(213, 159);
            this.ibtnAdd.Name = "ibtnAdd";
            this.ibtnAdd.Size = new System.Drawing.Size(75, 23);
            this.ibtnAdd.TabIndex = 9;
            this.ibtnAdd.Text = "Add";
            this.ibtnAdd.UseVisualStyleBackColor = true;
            this.ibtnAdd.Click += new System.EventHandler(this.ibtnAdd_Click);
            // 
            // FormAddPlayerToTeam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(381, 201);
            this.Controls.Add(this.ibtnAdd);
            this.Controls.Add(this.ibtnCancel);
            this.Controls.Add(this.cbbPlayer);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbbTeam);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbbTournament);
            this.Controls.Add(this.lblTournament);
            this.Controls.Add(this.lblChampionships);
            this.Controls.Add(this.cbbChampionship);
            this.Name = "FormAddPlayerToTeam";
            this.Text = "Add Player To Team";
            this.Load += new System.EventHandler(this.FormAddPlayerToTeam_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbbChampionship;
        private System.Windows.Forms.Label lblChampionships;
        private System.Windows.Forms.Label lblTournament;
        private System.Windows.Forms.ComboBox cbbTournament;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbbTeam;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbbPlayer;
        private FontAwesome.Sharp.IconButton ibtnCancel;
        private FontAwesome.Sharp.IconButton ibtnAdd;
    }
}
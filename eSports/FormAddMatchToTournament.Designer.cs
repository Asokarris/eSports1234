namespace eSports
{
    partial class FormAddMatchToTournament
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
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnCreate = new System.Windows.Forms.Button();
            this.lblPointsA = new System.Windows.Forms.Label();
            this.nudPointsB = new System.Windows.Forms.NumericUpDown();
            this.nudPointsA = new System.Windows.Forms.NumericUpDown();
            this.lblTeamB = new System.Windows.Forms.Label();
            this.lblTeamA = new System.Windows.Forms.Label();
            this.lblVS = new System.Windows.Forms.Label();
            this.cbbTeamB = new System.Windows.Forms.ComboBox();
            this.cbbTeamA = new System.Windows.Forms.ComboBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.mtxtDate = new System.Windows.Forms.MaskedTextBox();
            this.txtID = new System.Windows.Forms.TextBox();
            this.lblID = new System.Windows.Forms.Label();
            this.cbbTournament = new System.Windows.Forms.ComboBox();
            this.lblTournament = new System.Windows.Forms.Label();
            this.lblChampionships = new System.Windows.Forms.Label();
            this.cbbChampionship = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudPointsB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPointsA)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.AutoSize = true;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnCancel.Location = new System.Drawing.Point(291, 176);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(74, 27);
            this.btnCancel.TabIndex = 82;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.AutoSize = true;
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnCreate.Location = new System.Drawing.Point(230, 176);
            this.btnCreate.Margin = new System.Windows.Forms.Padding(2);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(56, 27);
            this.btnCreate.TabIndex = 81;
            this.btnCreate.Text = "Add";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // lblPointsA
            // 
            this.lblPointsA.AutoSize = true;
            this.lblPointsA.Location = new System.Drawing.Point(147, 123);
            this.lblPointsA.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPointsA.Name = "lblPointsA";
            this.lblPointsA.Size = new System.Drawing.Size(36, 13);
            this.lblPointsA.TabIndex = 80;
            this.lblPointsA.Text = "Points";
            // 
            // nudPointsB
            // 
            this.nudPointsB.Location = new System.Drawing.Point(275, 140);
            this.nudPointsB.Margin = new System.Windows.Forms.Padding(2);
            this.nudPointsB.Name = "nudPointsB";
            this.nudPointsB.Size = new System.Drawing.Size(90, 20);
            this.nudPointsB.TabIndex = 79;
            // 
            // nudPointsA
            // 
            this.nudPointsA.Location = new System.Drawing.Point(150, 140);
            this.nudPointsA.Margin = new System.Windows.Forms.Padding(2);
            this.nudPointsA.Name = "nudPointsA";
            this.nudPointsA.Size = new System.Drawing.Size(90, 20);
            this.nudPointsA.TabIndex = 78;
            // 
            // lblTeamB
            // 
            this.lblTeamB.AutoSize = true;
            this.lblTeamB.Location = new System.Drawing.Point(272, 85);
            this.lblTeamB.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTeamB.Name = "lblTeamB";
            this.lblTeamB.Size = new System.Drawing.Size(44, 13);
            this.lblTeamB.TabIndex = 77;
            this.lblTeamB.Text = "Team B";
            // 
            // lblTeamA
            // 
            this.lblTeamA.AutoSize = true;
            this.lblTeamA.Location = new System.Drawing.Point(147, 85);
            this.lblTeamA.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTeamA.Name = "lblTeamA";
            this.lblTeamA.Size = new System.Drawing.Size(44, 13);
            this.lblTeamA.TabIndex = 76;
            this.lblTeamA.Text = "Team A";
            // 
            // lblVS
            // 
            this.lblVS.AutoSize = true;
            this.lblVS.Location = new System.Drawing.Point(252, 107);
            this.lblVS.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblVS.Name = "lblVS";
            this.lblVS.Size = new System.Drawing.Size(19, 13);
            this.lblVS.TabIndex = 75;
            this.lblVS.Text = "Vs";
            // 
            // cbbTeamB
            // 
            this.cbbTeamB.FormattingEnabled = true;
            this.cbbTeamB.Location = new System.Drawing.Point(274, 101);
            this.cbbTeamB.Margin = new System.Windows.Forms.Padding(2);
            this.cbbTeamB.Name = "cbbTeamB";
            this.cbbTeamB.Size = new System.Drawing.Size(100, 21);
            this.cbbTeamB.TabIndex = 74;
            this.cbbTeamB.Enabled = false;
            this.cbbTeamB.SelectedIndexChanged += new System.EventHandler(this.cbbSelection_SelectedIndexChanged);
            // 
            // cbbTeamA
            // 
            this.cbbTeamA.FormattingEnabled = true;
            this.cbbTeamA.Location = new System.Drawing.Point(149, 101);
            this.cbbTeamA.Margin = new System.Windows.Forms.Padding(2);
            this.cbbTeamA.Name = "cbbTeamA";
            this.cbbTeamA.Size = new System.Drawing.Size(100, 21);
            this.cbbTeamA.TabIndex = 73;
            this.cbbTeamA.Enabled = false;
            this.cbbTeamA.SelectedIndexChanged += new System.EventHandler(this.cbbSelection_SelectedIndexChanged);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(5, 123);
            this.lblDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(30, 13);
            this.lblDate.TabIndex = 72;
            this.lblDate.Text = "Date";
            // 
            // mtxtDate
            // 
            this.mtxtDate.Location = new System.Drawing.Point(7, 139);
            this.mtxtDate.Margin = new System.Windows.Forms.Padding(2);
            this.mtxtDate.Mask = "00/00/0000";
            this.mtxtDate.Name = "mtxtDate";
            this.mtxtDate.Size = new System.Drawing.Size(75, 20);
            this.mtxtDate.TabIndex = 71;
            this.mtxtDate.ValidatingType = typeof(System.DateTime);
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(8, 101);
            this.txtID.Margin = new System.Windows.Forms.Padding(2);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(109, 20);
            this.txtID.TabIndex = 70;
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(8, 85);
            this.lblID.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(18, 13);
            this.lblID.TabIndex = 69;
            this.lblID.Text = "ID";
            // 
            // cbbTournament
            // 
            this.cbbTournament.FormattingEnabled = true;
            this.cbbTournament.Location = new System.Drawing.Point(150, 46);
            this.cbbTournament.Name = "cbbTournament";
            this.cbbTournament.Size = new System.Drawing.Size(215, 21);
            this.cbbTournament.TabIndex = 86;
            this.cbbTournament.Enabled = false;
            this.cbbTournament.SelectedIndexChanged += new System.EventHandler(this.cbbTournament_SelectedIndexChanged);
            // 
            // lblTournament
            // 
            this.lblTournament.AutoSize = true;
            this.lblTournament.Location = new System.Drawing.Point(8, 49);
            this.lblTournament.Name = "lblTournament";
            this.lblTournament.Size = new System.Drawing.Size(67, 13);
            this.lblTournament.TabIndex = 85;
            this.lblTournament.Text = "Tournament:";
            // 
            // lblChampionships
            // 
            this.lblChampionships.AutoSize = true;
            this.lblChampionships.Location = new System.Drawing.Point(8, 9);
            this.lblChampionships.Name = "lblChampionships";
            this.lblChampionships.Size = new System.Drawing.Size(76, 13);
            this.lblChampionships.TabIndex = 84;
            this.lblChampionships.Text = "Championship:";
            // 
            // cbbChampionship
            // 
            this.cbbChampionship.FormattingEnabled = true;
            this.cbbChampionship.Location = new System.Drawing.Point(150, 6);
            this.cbbChampionship.Name = "cbbChampionship";
            this.cbbChampionship.Size = new System.Drawing.Size(215, 21);
            this.cbbChampionship.TabIndex = 83;
            this.cbbChampionship.SelectedIndexChanged += new System.EventHandler(this.cbbChampionship_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(271, 123);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 13);
            this.label1.TabIndex = 87;
            this.label1.Text = "Points";
            // 
            // FormAddMatchToTournament
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(394, 222);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbbTournament);
            this.Controls.Add(this.lblTournament);
            this.Controls.Add(this.lblChampionships);
            this.Controls.Add(this.cbbChampionship);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.lblPointsA);
            this.Controls.Add(this.nudPointsB);
            this.Controls.Add(this.nudPointsA);
            this.Controls.Add(this.lblTeamB);
            this.Controls.Add(this.lblTeamA);
            this.Controls.Add(this.lblVS);
            this.Controls.Add(this.cbbTeamB);
            this.Controls.Add(this.cbbTeamA);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.mtxtDate);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.lblID);
            this.Name = "FormAddMatchToTournament";
            this.Text = "FormAddMatchToTournament";
            this.Load += new System.EventHandler(this.FormAddMatchToTournament_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudPointsB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPointsA)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Label lblPointsA;
        private System.Windows.Forms.NumericUpDown nudPointsB;
        private System.Windows.Forms.NumericUpDown nudPointsA;
        private System.Windows.Forms.Label lblTeamB;
        private System.Windows.Forms.Label lblTeamA;
        private System.Windows.Forms.Label lblVS;
        private System.Windows.Forms.ComboBox cbbTeamB;
        private System.Windows.Forms.ComboBox cbbTeamA;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.MaskedTextBox mtxtDate;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.ComboBox cbbTournament;
        private System.Windows.Forms.Label lblTournament;
        private System.Windows.Forms.Label lblChampionships;
        private System.Windows.Forms.ComboBox cbbChampionship;
        private System.Windows.Forms.Label label1;
    }
}
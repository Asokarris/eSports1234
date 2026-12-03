namespace eSports
{
    partial class Form1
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
            this.tbcPages = new System.Windows.Forms.TabControl();
            this.tbpTournamets = new System.Windows.Forms.TabPage();
            this.tbpMatches = new System.Windows.Forms.TabPage();
            this.tbpTeamsView = new System.Windows.Forms.TabPage();
            this.tbpNavigation = new System.Windows.Forms.TabPage();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.txtLogs = new System.Windows.Forms.TextBox();
            this.dtpLogs = new System.Windows.Forms.DateTimePicker();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.iconButton1 = new FontAwesome.Sharp.IconButton();
            this.iconButton2 = new FontAwesome.Sharp.IconButton();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.iconButton4 = new FontAwesome.Sharp.IconButton();
            this.iconButton5 = new FontAwesome.Sharp.IconButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ibtnDeletePlayer = new FontAwesome.Sharp.IconButton();
            this.ibtnDeleteMatch = new FontAwesome.Sharp.IconButton();
            this.ibtnDeleteTeam = new FontAwesome.Sharp.IconButton();
            this.ibtnDeleteTournament = new FontAwesome.Sharp.IconButton();
            this.ibtnDeleteChampionship = new FontAwesome.Sharp.IconButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ibtnAssociateTeamToTournament = new FontAwesome.Sharp.IconButton();
            this.ibtnAssociateMatchToTournament = new FontAwesome.Sharp.IconButton();
            this.ibtnAssociatePlayerToTeam = new FontAwesome.Sharp.IconButton();
            this.gpbCreateObjects = new System.Windows.Forms.GroupBox();
            this.ibtnCreateTournament = new FontAwesome.Sharp.IconButton();
            this.ibtnCreateTeam = new FontAwesome.Sharp.IconButton();
            this.ibtnCreatePlayer = new FontAwesome.Sharp.IconButton();
            this.ibtnCreateChampionship = new FontAwesome.Sharp.IconButton();
            this.cbbChampionships = new System.Windows.Forms.ComboBox();
            this.lblChampionships = new System.Windows.Forms.Label();
            this.btnTheme = new System.Windows.Forms.Button();
            this.tbcPages.SuspendLayout();
            this.tbpNavigation.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.gpbCreateObjects.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbcPages
            // 
            this.tbcPages.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbcPages.Controls.Add(this.tbpTournamets);
            this.tbcPages.Controls.Add(this.tbpMatches);
            this.tbcPages.Controls.Add(this.tbpTeamsView);
            this.tbcPages.Controls.Add(this.tbpNavigation);
            this.tbcPages.Location = new System.Drawing.Point(0, 28);
            this.tbcPages.Margin = new System.Windows.Forms.Padding(2);
            this.tbcPages.Name = "tbcPages";
            this.tbcPages.SelectedIndex = 0;
            this.tbcPages.Size = new System.Drawing.Size(1226, 568);
            this.tbcPages.TabIndex = 0;
            // 
            // tbpTournamets
            // 
            this.tbpTournamets.BackColor = System.Drawing.Color.Gray;
            this.tbpTournamets.Location = new System.Drawing.Point(4, 22);
            this.tbpTournamets.Margin = new System.Windows.Forms.Padding(2);
            this.tbpTournamets.Name = "tbpTournamets";
            this.tbpTournamets.Padding = new System.Windows.Forms.Padding(3);
            this.tbpTournamets.Size = new System.Drawing.Size(1218, 542);
            this.tbpTournamets.TabIndex = 1;
            this.tbpTournamets.Text = "Tournaments";
            // 
            // tbpMatches
            // 
            this.tbpMatches.AutoScroll = true;
            this.tbpMatches.Location = new System.Drawing.Point(4, 22);
            this.tbpMatches.Name = "tbpMatches";
            this.tbpMatches.Padding = new System.Windows.Forms.Padding(3);
            this.tbpMatches.Size = new System.Drawing.Size(1218, 542);
            this.tbpMatches.TabIndex = 0;
            this.tbpMatches.Text = "Matches";
            this.tbpMatches.UseVisualStyleBackColor = true;
            // 
            // tbpTeamsView
            // 
            this.tbpTeamsView.Location = new System.Drawing.Point(4, 22);
            this.tbpTeamsView.Margin = new System.Windows.Forms.Padding(2);
            this.tbpTeamsView.Name = "tbpTeamsView";
            this.tbpTeamsView.Padding = new System.Windows.Forms.Padding(2);
            this.tbpTeamsView.Size = new System.Drawing.Size(1218, 542);
            this.tbpTeamsView.TabIndex = 3;
            this.tbpTeamsView.Text = "Tournament Teams";
            this.tbpTeamsView.UseVisualStyleBackColor = true;
            // 
            // tbpNavigation
            // 
            this.tbpNavigation.Controls.Add(this.groupBox5);
            this.tbpNavigation.Controls.Add(this.groupBox4);
            this.tbpNavigation.Controls.Add(this.groupBox3);
            this.tbpNavigation.Controls.Add(this.groupBox2);
            this.tbpNavigation.Controls.Add(this.groupBox1);
            this.tbpNavigation.Controls.Add(this.gpbCreateObjects);
            this.tbpNavigation.Location = new System.Drawing.Point(4, 22);
            this.tbpNavigation.Name = "tbpNavigation";
            this.tbpNavigation.Padding = new System.Windows.Forms.Padding(3);
            this.tbpNavigation.Size = new System.Drawing.Size(1218, 542);
            this.tbpNavigation.TabIndex = 2;
            this.tbpNavigation.Text = "Navegação";
            this.tbpNavigation.UseVisualStyleBackColor = true;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.txtLogs);
            this.groupBox5.Controls.Add(this.dtpLogs);
            this.groupBox5.Location = new System.Drawing.Point(461, 152);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(315, 225);
            this.groupBox5.TabIndex = 10;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Logs";
            // 
            // txtLogs
            // 
            this.txtLogs.Location = new System.Drawing.Point(0, 38);
            this.txtLogs.Multiline = true;
            this.txtLogs.Name = "txtLogs";
            this.txtLogs.ReadOnly = true;
            this.txtLogs.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtLogs.Size = new System.Drawing.Size(315, 187);
            this.txtLogs.TabIndex = 8;
            // 
            // dtpLogs
            // 
            this.dtpLogs.Location = new System.Drawing.Point(143, 12);
            this.dtpLogs.Name = "dtpLogs";
            this.dtpLogs.Size = new System.Drawing.Size(166, 20);
            this.dtpLogs.TabIndex = 9;
            this.dtpLogs.ValueChanged += new System.EventHandler(this.dtpLogs_ValueChanged);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.iconButton1);
            this.groupBox4.Controls.Add(this.iconButton2);
            this.groupBox4.Location = new System.Drawing.Point(461, 78);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox4.Size = new System.Drawing.Size(315, 69);
            this.groupBox4.TabIndex = 7;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Export";
            // 
            // iconButton1
            // 
            this.iconButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.iconButton1.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconButton1.IconColor = System.Drawing.Color.Gold;
            this.iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButton1.Location = new System.Drawing.Point(149, 14);
            this.iconButton1.Margin = new System.Windows.Forms.Padding(2);
            this.iconButton1.Name = "iconButton1";
            this.iconButton1.Size = new System.Drawing.Size(142, 42);
            this.iconButton1.TabIndex = 2;
            this.iconButton1.Text = "Xml";
            this.iconButton1.UseVisualStyleBackColor = true;
            this.iconButton1.Click += new System.EventHandler(this.ExportXml_Click);
            // 
            // iconButton2
            // 
            this.iconButton2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.iconButton2.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconButton2.IconColor = System.Drawing.Color.Gold;
            this.iconButton2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButton2.Location = new System.Drawing.Point(3, 14);
            this.iconButton2.Margin = new System.Windows.Forms.Padding(2);
            this.iconButton2.Name = "iconButton2";
            this.iconButton2.Size = new System.Drawing.Size(142, 42);
            this.iconButton2.TabIndex = 1;
            this.iconButton2.Text = "Json";
            this.iconButton2.UseVisualStyleBackColor = true;
            this.iconButton2.Click += new System.EventHandler(this.iconButton2_Click_1);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.iconButton4);
            this.groupBox3.Controls.Add(this.iconButton5);
            this.groupBox3.Location = new System.Drawing.Point(461, 5);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox3.Size = new System.Drawing.Size(315, 69);
            this.groupBox3.TabIndex = 6;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Import";
            // 
            // iconButton4
            // 
            this.iconButton4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.iconButton4.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconButton4.IconColor = System.Drawing.Color.Gold;
            this.iconButton4.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButton4.Location = new System.Drawing.Point(149, 14);
            this.iconButton4.Margin = new System.Windows.Forms.Padding(2);
            this.iconButton4.Name = "iconButton4";
            this.iconButton4.Size = new System.Drawing.Size(142, 42);
            this.iconButton4.TabIndex = 2;
            this.iconButton4.Text = "Xml";
            this.iconButton4.UseVisualStyleBackColor = true;
            this.iconButton4.Click += new System.EventHandler(this.ImportXml_Click);
            // 
            // iconButton5
            // 
            this.iconButton5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.iconButton5.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconButton5.IconColor = System.Drawing.Color.Gold;
            this.iconButton5.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton5.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButton5.Location = new System.Drawing.Point(3, 14);
            this.iconButton5.Margin = new System.Windows.Forms.Padding(2);
            this.iconButton5.Name = "iconButton5";
            this.iconButton5.Size = new System.Drawing.Size(142, 42);
            this.iconButton5.TabIndex = 1;
            this.iconButton5.Text = "Json";
            this.iconButton5.UseVisualStyleBackColor = true;
            this.iconButton5.Click += new System.EventHandler(this.iconButton5_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ibtnDeletePlayer);
            this.groupBox2.Controls.Add(this.ibtnDeleteMatch);
            this.groupBox2.Controls.Add(this.ibtnDeleteTeam);
            this.groupBox2.Controls.Add(this.ibtnDeleteTournament);
            this.groupBox2.Controls.Add(this.ibtnDeleteChampionship);
            this.groupBox2.Location = new System.Drawing.Point(7, 260);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(449, 117);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Delete Objects";
            // 
            // ibtnDeletePlayer
            // 
            this.ibtnDeletePlayer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.ibtnDeletePlayer.IconChar = FontAwesome.Sharp.IconChar.None;
            this.ibtnDeletePlayer.IconColor = System.Drawing.Color.Gold;
            this.ibtnDeletePlayer.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibtnDeletePlayer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibtnDeletePlayer.Location = new System.Drawing.Point(149, 60);
            this.ibtnDeletePlayer.Margin = new System.Windows.Forms.Padding(2);
            this.ibtnDeletePlayer.Name = "ibtnDeletePlayer";
            this.ibtnDeletePlayer.Size = new System.Drawing.Size(142, 42);
            this.ibtnDeletePlayer.TabIndex = 5;
            this.ibtnDeletePlayer.Text = "Delete Player";
            this.ibtnDeletePlayer.UseVisualStyleBackColor = true;
            this.ibtnDeletePlayer.Click += new System.EventHandler(this.ibtnDeletePlayer_Click);
            // 
            // ibtnDeleteMatch
            // 
            this.ibtnDeleteMatch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.ibtnDeleteMatch.IconChar = FontAwesome.Sharp.IconChar.None;
            this.ibtnDeleteMatch.IconColor = System.Drawing.Color.Gold;
            this.ibtnDeleteMatch.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibtnDeleteMatch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibtnDeleteMatch.Location = new System.Drawing.Point(295, 60);
            this.ibtnDeleteMatch.Margin = new System.Windows.Forms.Padding(2);
            this.ibtnDeleteMatch.Name = "ibtnDeleteMatch";
            this.ibtnDeleteMatch.Size = new System.Drawing.Size(142, 42);
            this.ibtnDeleteMatch.TabIndex = 4;
            this.ibtnDeleteMatch.Text = "Delete Match";
            this.ibtnDeleteMatch.UseVisualStyleBackColor = true;
            this.ibtnDeleteMatch.Click += new System.EventHandler(this.ibtnDeleteMatch_Click);
            // 
            // ibtnDeleteTeam
            // 
            this.ibtnDeleteTeam.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.ibtnDeleteTeam.IconChar = FontAwesome.Sharp.IconChar.None;
            this.ibtnDeleteTeam.IconColor = System.Drawing.Color.Gold;
            this.ibtnDeleteTeam.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibtnDeleteTeam.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibtnDeleteTeam.Location = new System.Drawing.Point(3, 60);
            this.ibtnDeleteTeam.Margin = new System.Windows.Forms.Padding(2);
            this.ibtnDeleteTeam.Name = "ibtnDeleteTeam";
            this.ibtnDeleteTeam.Size = new System.Drawing.Size(142, 42);
            this.ibtnDeleteTeam.TabIndex = 3;
            this.ibtnDeleteTeam.Text = "Delete Team";
            this.ibtnDeleteTeam.UseVisualStyleBackColor = true;
            this.ibtnDeleteTeam.Click += new System.EventHandler(this.ibtnDeleteTeam_Click);
            // 
            // ibtnDeleteTournament
            // 
            this.ibtnDeleteTournament.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.ibtnDeleteTournament.IconChar = FontAwesome.Sharp.IconChar.None;
            this.ibtnDeleteTournament.IconColor = System.Drawing.Color.Gold;
            this.ibtnDeleteTournament.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibtnDeleteTournament.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibtnDeleteTournament.Location = new System.Drawing.Point(221, 14);
            this.ibtnDeleteTournament.Margin = new System.Windows.Forms.Padding(2);
            this.ibtnDeleteTournament.Name = "ibtnDeleteTournament";
            this.ibtnDeleteTournament.Size = new System.Drawing.Size(160, 42);
            this.ibtnDeleteTournament.TabIndex = 2;
            this.ibtnDeleteTournament.Text = "Delete Tournament";
            this.ibtnDeleteTournament.UseVisualStyleBackColor = true;
            this.ibtnDeleteTournament.Click += new System.EventHandler(this.ibtnDeleteTournament_Click);
            // 
            // ibtnDeleteChampionship
            // 
            this.ibtnDeleteChampionship.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.ibtnDeleteChampionship.IconChar = FontAwesome.Sharp.IconChar.None;
            this.ibtnDeleteChampionship.IconColor = System.Drawing.Color.Gold;
            this.ibtnDeleteChampionship.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibtnDeleteChampionship.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibtnDeleteChampionship.Location = new System.Drawing.Point(3, 14);
            this.ibtnDeleteChampionship.Margin = new System.Windows.Forms.Padding(2);
            this.ibtnDeleteChampionship.Name = "ibtnDeleteChampionship";
            this.ibtnDeleteChampionship.Size = new System.Drawing.Size(214, 42);
            this.ibtnDeleteChampionship.TabIndex = 1;
            this.ibtnDeleteChampionship.Text = "Delete Championship";
            this.ibtnDeleteChampionship.UseVisualStyleBackColor = true;
            this.ibtnDeleteChampionship.Click += new System.EventHandler(this.ibtnDeleteChampionship_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.ibtnAssociateTeamToTournament);
            this.groupBox1.Controls.Add(this.ibtnAssociateMatchToTournament);
            this.groupBox1.Controls.Add(this.ibtnAssociatePlayerToTeam);
            this.groupBox1.Location = new System.Drawing.Point(4, 151);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(452, 105);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Associate Objects";
            // 
            // ibtnAssociateTeamToTournament
            // 
            this.ibtnAssociateTeamToTournament.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.ibtnAssociateTeamToTournament.IconChar = FontAwesome.Sharp.IconChar.None;
            this.ibtnAssociateTeamToTournament.IconColor = System.Drawing.Color.Gold;
            this.ibtnAssociateTeamToTournament.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibtnAssociateTeamToTournament.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibtnAssociateTeamToTournament.Location = new System.Drawing.Point(224, 17);
            this.ibtnAssociateTeamToTournament.Margin = new System.Windows.Forms.Padding(2);
            this.ibtnAssociateTeamToTournament.Name = "ibtnAssociateTeamToTournament";
            this.ibtnAssociateTeamToTournament.Size = new System.Drawing.Size(193, 42);
            this.ibtnAssociateTeamToTournament.TabIndex = 2;
            this.ibtnAssociateTeamToTournament.Text = "Add team to tournament";
            this.ibtnAssociateTeamToTournament.UseVisualStyleBackColor = true;
            this.ibtnAssociateTeamToTournament.Click += new System.EventHandler(this.ibtnAssociateTeamToTournament_Click);
            // 
            // ibtnAssociateMatchToTournament
            // 
            this.ibtnAssociateMatchToTournament.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.ibtnAssociateMatchToTournament.IconChar = FontAwesome.Sharp.IconChar.None;
            this.ibtnAssociateMatchToTournament.IconColor = System.Drawing.Color.Gold;
            this.ibtnAssociateMatchToTournament.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibtnAssociateMatchToTournament.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibtnAssociateMatchToTournament.Location = new System.Drawing.Point(4, 17);
            this.ibtnAssociateMatchToTournament.Margin = new System.Windows.Forms.Padding(2);
            this.ibtnAssociateMatchToTournament.Name = "ibtnAssociateMatchToTournament";
            this.ibtnAssociateMatchToTournament.Size = new System.Drawing.Size(216, 42);
            this.ibtnAssociateMatchToTournament.TabIndex = 1;
            this.ibtnAssociateMatchToTournament.Text = "Add match to tournament";
            this.ibtnAssociateMatchToTournament.UseVisualStyleBackColor = true;
            this.ibtnAssociateMatchToTournament.Click += new System.EventHandler(this.ibtnAssociateMatchToTournament_Click);
            // 
            // ibtnAssociatePlayerToTeam
            // 
            this.ibtnAssociatePlayerToTeam.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.ibtnAssociatePlayerToTeam.IconChar = FontAwesome.Sharp.IconChar.None;
            this.ibtnAssociatePlayerToTeam.IconColor = System.Drawing.Color.Gold;
            this.ibtnAssociatePlayerToTeam.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibtnAssociatePlayerToTeam.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibtnAssociatePlayerToTeam.Location = new System.Drawing.Point(4, 59);
            this.ibtnAssociatePlayerToTeam.Margin = new System.Windows.Forms.Padding(2);
            this.ibtnAssociatePlayerToTeam.Name = "ibtnAssociatePlayerToTeam";
            this.ibtnAssociatePlayerToTeam.Size = new System.Drawing.Size(156, 42);
            this.ibtnAssociatePlayerToTeam.TabIndex = 0;
            this.ibtnAssociatePlayerToTeam.Text = "Add player to team";
            this.ibtnAssociatePlayerToTeam.UseVisualStyleBackColor = true;
            this.ibtnAssociatePlayerToTeam.Click += new System.EventHandler(this.ibtnAssociatePlayerToTeam_Click);
            // 
            // gpbCreateObjects
            // 
            this.gpbCreateObjects.Controls.Add(this.ibtnCreateTournament);
            this.gpbCreateObjects.Controls.Add(this.ibtnCreateTeam);
            this.gpbCreateObjects.Controls.Add(this.ibtnCreatePlayer);
            this.gpbCreateObjects.Controls.Add(this.ibtnCreateChampionship);
            this.gpbCreateObjects.Location = new System.Drawing.Point(4, 5);
            this.gpbCreateObjects.Margin = new System.Windows.Forms.Padding(2);
            this.gpbCreateObjects.Name = "gpbCreateObjects";
            this.gpbCreateObjects.Padding = new System.Windows.Forms.Padding(2);
            this.gpbCreateObjects.Size = new System.Drawing.Size(452, 142);
            this.gpbCreateObjects.TabIndex = 0;
            this.gpbCreateObjects.TabStop = false;
            this.gpbCreateObjects.Text = "Create Objects";
            // 
            // ibtnCreateTournament
            // 
            this.ibtnCreateTournament.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.ibtnCreateTournament.IconChar = FontAwesome.Sharp.IconChar.User;
            this.ibtnCreateTournament.IconColor = System.Drawing.Color.Black;
            this.ibtnCreateTournament.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibtnCreateTournament.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibtnCreateTournament.Location = new System.Drawing.Point(4, 60);
            this.ibtnCreateTournament.Margin = new System.Windows.Forms.Padding(2);
            this.ibtnCreateTournament.Name = "ibtnCreateTournament";
            this.ibtnCreateTournament.Size = new System.Drawing.Size(207, 42);
            this.ibtnCreateTournament.TabIndex = 2;
            this.ibtnCreateTournament.Text = "Create Tournament";
            this.ibtnCreateTournament.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ibtnCreateTournament.UseVisualStyleBackColor = true;
            this.ibtnCreateTournament.Click += new System.EventHandler(this.iconButton2_Click);
            // 
            // ibtnCreateTeam
            // 
            this.ibtnCreateTeam.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.ibtnCreateTeam.IconChar = FontAwesome.Sharp.IconChar.Users;
            this.ibtnCreateTeam.IconColor = System.Drawing.Color.Black;
            this.ibtnCreateTeam.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibtnCreateTeam.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibtnCreateTeam.Location = new System.Drawing.Point(216, 61);
            this.ibtnCreateTeam.Name = "ibtnCreateTeam";
            this.ibtnCreateTeam.Size = new System.Drawing.Size(159, 41);
            this.ibtnCreateTeam.TabIndex = 3;
            this.ibtnCreateTeam.Text = "Create Team";
            this.ibtnCreateTeam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ibtnCreateTeam.UseVisualStyleBackColor = true;
            this.ibtnCreateTeam.Click += new System.EventHandler(this.CreateTeam_Click);
            // 
            // ibtnCreatePlayer
            // 
            this.ibtnCreatePlayer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.ibtnCreatePlayer.IconChar = FontAwesome.Sharp.IconChar.User;
            this.ibtnCreatePlayer.IconColor = System.Drawing.Color.Black;
            this.ibtnCreatePlayer.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibtnCreatePlayer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibtnCreatePlayer.Location = new System.Drawing.Point(215, 14);
            this.ibtnCreatePlayer.Margin = new System.Windows.Forms.Padding(2);
            this.ibtnCreatePlayer.Name = "ibtnCreatePlayer";
            this.ibtnCreatePlayer.Size = new System.Drawing.Size(160, 42);
            this.ibtnCreatePlayer.TabIndex = 1;
            this.ibtnCreatePlayer.Text = "Create Player";
            this.ibtnCreatePlayer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ibtnCreatePlayer.UseVisualStyleBackColor = true;
            this.ibtnCreatePlayer.Click += new System.EventHandler(this.iconButton1_Click);
            // 
            // ibtnCreateChampionship
            // 
            this.ibtnCreateChampionship.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.ibtnCreateChampionship.IconChar = FontAwesome.Sharp.IconChar.Trophy;
            this.ibtnCreateChampionship.IconColor = System.Drawing.Color.Gold;
            this.ibtnCreateChampionship.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibtnCreateChampionship.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibtnCreateChampionship.Location = new System.Drawing.Point(3, 14);
            this.ibtnCreateChampionship.Margin = new System.Windows.Forms.Padding(2);
            this.ibtnCreateChampionship.Name = "ibtnCreateChampionship";
            this.ibtnCreateChampionship.Size = new System.Drawing.Size(208, 42);
            this.ibtnCreateChampionship.TabIndex = 0;
            this.ibtnCreateChampionship.Text = "Create Championship";
            this.ibtnCreateChampionship.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ibtnCreateChampionship.UseVisualStyleBackColor = true;
            this.ibtnCreateChampionship.Click += new System.EventHandler(this.ibtnCreateChampionship_Click);
            // 
            // cbbChampionships
            // 
            this.cbbChampionships.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbChampionships.FormattingEnabled = true;
            this.cbbChampionships.Location = new System.Drawing.Point(80, 6);
            this.cbbChampionships.Margin = new System.Windows.Forms.Padding(2);
            this.cbbChampionships.Name = "cbbChampionships";
            this.cbbChampionships.Size = new System.Drawing.Size(270, 21);
            this.cbbChampionships.TabIndex = 1;
            this.cbbChampionships.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // lblChampionships
            // 
            this.lblChampionships.Location = new System.Drawing.Point(1, 9);
            this.lblChampionships.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblChampionships.Name = "lblChampionships";
            this.lblChampionships.Size = new System.Drawing.Size(75, 19);
            this.lblChampionships.TabIndex = 0;
            this.lblChampionships.Text = "Championship:";
            this.lblChampionships.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnTheme
            // 
            this.btnTheme.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTheme.Location = new System.Drawing.Point(736, 2);
            this.btnTheme.Name = "btnTheme";
            this.btnTheme.Size = new System.Drawing.Size(128, 24);
            this.btnTheme.TabIndex = 2;
            this.btnTheme.Text = "Switch to dark mode";
            this.btnTheme.UseVisualStyleBackColor = true;
            this.btnTheme.Click += new System.EventHandler(this.btnTheme_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(866, 498);
            this.Controls.Add(this.btnTheme);
            this.Controls.Add(this.lblChampionships);
            this.Controls.Add(this.cbbChampionships);
            this.Controls.Add(this.tbcPages);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tbcPages.ResumeLayout(false);
            this.tbpNavigation.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.gpbCreateObjects.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbcPages;
        private System.Windows.Forms.TabPage tbpMatches;
        private System.Windows.Forms.TabPage tbpTournamets;
        private System.Windows.Forms.TabPage tbpNavigation;
        private System.Windows.Forms.ComboBox cbbChampionships;
        private System.Windows.Forms.TabPage tbpTeamsView;
        private System.Windows.Forms.Label lblChampionships;
        private System.Windows.Forms.GroupBox gpbCreateObjects;
        private FontAwesome.Sharp.IconButton ibtnCreateTournament;
        private FontAwesome.Sharp.IconButton ibtnCreateTeam;
        private FontAwesome.Sharp.IconButton ibtnCreatePlayer;
        private FontAwesome.Sharp.IconButton ibtnCreateChampionship;
        private System.Windows.Forms.GroupBox groupBox2;
        private FontAwesome.Sharp.IconButton ibtnDeletePlayer;
        private FontAwesome.Sharp.IconButton ibtnDeleteMatch;
        private FontAwesome.Sharp.IconButton ibtnDeleteTeam;
        private FontAwesome.Sharp.IconButton ibtnDeleteTournament;
        private FontAwesome.Sharp.IconButton ibtnDeleteChampionship;
        private System.Windows.Forms.GroupBox groupBox1;
        private FontAwesome.Sharp.IconButton ibtnAssociateTeamToTournament;
        private FontAwesome.Sharp.IconButton ibtnAssociateMatchToTournament;
        private FontAwesome.Sharp.IconButton ibtnAssociatePlayerToTeam;
        private System.Windows.Forms.GroupBox groupBox4;
        private FontAwesome.Sharp.IconButton iconButton1;
        private FontAwesome.Sharp.IconButton iconButton2;
        private System.Windows.Forms.GroupBox groupBox3;
        private FontAwesome.Sharp.IconButton iconButton4;
        private FontAwesome.Sharp.IconButton iconButton5;
        private System.Windows.Forms.Button btnTheme;
        private System.Windows.Forms.TextBox txtLogs;
        private System.Windows.Forms.DateTimePicker dtpLogs;
        private System.Windows.Forms.GroupBox groupBox5;
    }
}

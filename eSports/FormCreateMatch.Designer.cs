namespace eSports
{
    partial class FormCreateMatch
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
            this.txtID = new System.Windows.Forms.TextBox();
            this.lblID = new System.Windows.Forms.Label();
            this.mtxtDate = new System.Windows.Forms.MaskedTextBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.cbbTeamA = new System.Windows.Forms.ComboBox();
            this.cbbTeamB = new System.Windows.Forms.ComboBox();
            this.lblVS = new System.Windows.Forms.Label();
            this.lblTeamA = new System.Windows.Forms.Label();
            this.lblTeamB = new System.Windows.Forms.Label();
            this.nudPointsA = new System.Windows.Forms.NumericUpDown();
            this.nudPointsB = new System.Windows.Forms.NumericUpDown();
            this.lblPointsA = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnCreate = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudPointsA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPointsB)).BeginInit();
            this.SuspendLayout();
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(12, 28);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(100, 22);
            this.txtID.TabIndex = 16;
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(12, 9);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(20, 16);
            this.lblID.TabIndex = 15;
            this.lblID.Text = "ID";
            // 
            // mtxtDate
            // 
            this.mtxtDate.Location = new System.Drawing.Point(134, 28);
            this.mtxtDate.Mask = "00/00/0000";
            this.mtxtDate.Name = "mtxtDate";
            this.mtxtDate.Size = new System.Drawing.Size(99, 22);
            this.mtxtDate.TabIndex = 17;
            this.mtxtDate.ValidatingType = typeof(System.DateTime);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(131, 9);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(36, 16);
            this.lblDate.TabIndex = 18;
            this.lblDate.Text = "Data";
            // 
            // cbbTeamA
            // 
            this.cbbTeamA.FormattingEnabled = true;
            this.cbbTeamA.Location = new System.Drawing.Point(12, 97);
            this.cbbTeamA.Name = "cbbTeamA";
            this.cbbTeamA.Size = new System.Drawing.Size(132, 24);
            this.cbbTeamA.TabIndex = 19;
            // 
            // cbbTeamB
            // 
            this.cbbTeamB.FormattingEnabled = true;
            this.cbbTeamB.Location = new System.Drawing.Point(179, 97);
            this.cbbTeamB.Name = "cbbTeamB";
            this.cbbTeamB.Size = new System.Drawing.Size(132, 24);
            this.cbbTeamB.TabIndex = 20;
            // 
            // lblVS
            // 
            this.lblVS.AutoSize = true;
            this.lblVS.Location = new System.Drawing.Point(150, 105);
            this.lblVS.Name = "lblVS";
            this.lblVS.Size = new System.Drawing.Size(23, 16);
            this.lblVS.TabIndex = 21;
            this.lblVS.Text = "Vs";
            // 
            // lblTeamA
            // 
            this.lblTeamA.AutoSize = true;
            this.lblTeamA.Location = new System.Drawing.Point(9, 78);
            this.lblTeamA.Name = "lblTeamA";
            this.lblTeamA.Size = new System.Drawing.Size(62, 16);
            this.lblTeamA.TabIndex = 22;
            this.lblTeamA.Text = "Equipa A";
            // 
            // lblTeamB
            // 
            this.lblTeamB.AutoSize = true;
            this.lblTeamB.Location = new System.Drawing.Point(176, 78);
            this.lblTeamB.Name = "lblTeamB";
            this.lblTeamB.Size = new System.Drawing.Size(62, 16);
            this.lblTeamB.TabIndex = 23;
            this.lblTeamB.Text = "Equipa B";
            // 
            // nudPointsA
            // 
            this.nudPointsA.Location = new System.Drawing.Point(12, 159);
            this.nudPointsA.Name = "nudPointsA";
            this.nudPointsA.Size = new System.Drawing.Size(120, 22);
            this.nudPointsA.TabIndex = 24;
            // 
            // nudPointsB
            // 
            this.nudPointsB.Location = new System.Drawing.Point(179, 159);
            this.nudPointsB.Name = "nudPointsB";
            this.nudPointsB.Size = new System.Drawing.Size(120, 22);
            this.nudPointsB.TabIndex = 25;
            // 
            // lblPointsA
            // 
            this.lblPointsA.AutoSize = true;
            this.lblPointsA.Location = new System.Drawing.Point(9, 124);
            this.lblPointsA.Name = "lblPointsA";
            this.lblPointsA.Size = new System.Drawing.Size(49, 16);
            this.lblPointsA.TabIndex = 26;
            this.lblPointsA.Text = "Pontos";
            // 
            // btnCancel
            // 
            this.btnCancel.AutoSize = true;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnCancel.Location = new System.Drawing.Point(236, 197);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(86, 30);
            this.btnCancel.TabIndex = 68;
            this.btnCancel.Text = "Cancelar";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.AutoSize = true;
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnCreate.Location = new System.Drawing.Point(158, 197);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(75, 30);
            this.btnCreate.TabIndex = 67;
            this.btnCreate.Text = "Criar";
            this.btnCreate.Enabled = false;
            this.btnCreate.UseVisualStyleBackColor = true;
            // 
            // FormCreateMatch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(334, 275);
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
            this.Name = "FormCreateMatch";
            this.Text = "Criar Partida";
            this.Load += new System.EventHandler(this.FormCreateMatch_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudPointsA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPointsB)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.MaskedTextBox mtxtDate;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.ComboBox cbbTeamA;
        private System.Windows.Forms.ComboBox cbbTeamB;
        private System.Windows.Forms.Label lblVS;
        private System.Windows.Forms.Label lblTeamA;
        private System.Windows.Forms.Label lblTeamB;
        private System.Windows.Forms.NumericUpDown nudPointsA;
        private System.Windows.Forms.NumericUpDown nudPointsB;
        private System.Windows.Forms.Label lblPointsA;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnCreate;
    }
}
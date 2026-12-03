namespace eSports.UserControls
{
    partial class CreateTeamAddPlayer
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblNickname = new System.Windows.Forms.Label();
            this.ibtnAdd = new FontAwesome.Sharp.IconButton();
            this.ibtnRemove = new FontAwesome.Sharp.IconButton();
            this.ipbAvatar = new FontAwesome.Sharp.IconPictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.ipbAvatar)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNickname
            // 
            this.lblNickname.AutoSize = true;
            this.lblNickname.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblNickname.Location = new System.Drawing.Point(93, 0);
            this.lblNickname.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNickname.Name = "lblNickname";
            this.lblNickname.Size = new System.Drawing.Size(99, 25);
            this.lblNickname.TabIndex = 1;
            this.lblNickname.Text = "Nickname";
            // 
            // ibtnAdd
            // 
            this.ibtnAdd.BackColor = System.Drawing.SystemColors.Control;
            this.ibtnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.ibtnAdd.IconChar = FontAwesome.Sharp.IconChar.Plus;
            this.ibtnAdd.IconColor = System.Drawing.Color.Green;
            this.ibtnAdd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibtnAdd.IconSize = 24;
            this.ibtnAdd.Location = new System.Drawing.Point(191, 46);
            this.ibtnAdd.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ibtnAdd.Name = "ibtnAdd";
            this.ibtnAdd.Size = new System.Drawing.Size(32, 30);
            this.ibtnAdd.TabIndex = 2;
            this.ibtnAdd.UseVisualStyleBackColor = false;
            // 
            // ibtnRemove
            // 
            this.ibtnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.ibtnRemove.IconChar = FontAwesome.Sharp.IconChar.Minus;
            this.ibtnRemove.IconColor = System.Drawing.Color.Red;
            this.ibtnRemove.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibtnRemove.IconSize = 24;
            this.ibtnRemove.Location = new System.Drawing.Point(231, 46);
            this.ibtnRemove.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ibtnRemove.Name = "ibtnRemove";
            this.ibtnRemove.Size = new System.Drawing.Size(32, 30);
            this.ibtnRemove.TabIndex = 2;
            this.ibtnRemove.UseVisualStyleBackColor = true;
            // 
            // ipbAvatar
            // 
            this.ipbAvatar.BackColor = System.Drawing.SystemColors.Control;
            this.ipbAvatar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ipbAvatar.IconChar = FontAwesome.Sharp.IconChar.User;
            this.ipbAvatar.IconColor = System.Drawing.SystemColors.ControlText;
            this.ipbAvatar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ipbAvatar.IconSize = 79;
            this.ipbAvatar.Location = new System.Drawing.Point(0, 0);
            this.ipbAvatar.Margin = new System.Windows.Forms.Padding(4);
            this.ipbAvatar.Name = "ipbAvatar";
            this.ipbAvatar.Size = new System.Drawing.Size(85, 79);
            this.ipbAvatar.TabIndex = 3;
            this.ipbAvatar.TabStop = false;
            this.ipbAvatar.UseGdi = true;
            // 
            // CreateTeamAddPlayer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.ipbAvatar);
            this.Controls.Add(this.ibtnRemove);
            this.Controls.Add(this.ibtnAdd);
            this.Controls.Add(this.lblNickname);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "CreateTeamAddPlayer";
            this.Size = new System.Drawing.Size(267, 79);
            ((System.ComponentModel.ISupportInitialize)(this.ipbAvatar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblNickname;
        private FontAwesome.Sharp.IconButton ibtnAdd;
        private FontAwesome.Sharp.IconButton ibtnRemove;
        private FontAwesome.Sharp.IconPictureBox ipbAvatar;
    }
}

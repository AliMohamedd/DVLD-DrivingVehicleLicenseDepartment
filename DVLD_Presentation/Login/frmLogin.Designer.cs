namespace DVLD_Presentation.Login
{
    partial class frmLogin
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
            this.lblLoginFailed = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.tbPassword = new System.Windows.Forms.TextBox();
            this.pTbPassword = new System.Windows.Forms.Panel();
            this.btnLogin = new System.Windows.Forms.Button();
            this.pbLogo = new System.Windows.Forms.PictureBox();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblLogin = new System.Windows.Forms.Label();
            this.cbRememberMe = new System.Windows.Forms.CheckBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.pbIconUserName = new System.Windows.Forms.PictureBox();
            this.lblUserName = new System.Windows.Forms.Label();
            this.pbPassword = new System.Windows.Forms.PictureBox();
            this.pTbUserName = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.cbShowNewPassword = new System.Windows.Forms.CheckBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.pbConfirmationPassword = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.tbNewPassword = new System.Windows.Forms.TextBox();
            this.pTbNewPassword = new System.Windows.Forms.Panel();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.tbUserName = new System.Windows.Forms.TextBox();
            this.pTbConfirmPassword = new System.Windows.Forms.Panel();
            this.gbFirstLogin = new System.Windows.Forms.GroupBox();
            this.tbConfirmPassword = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.pTbPassword.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIconUserName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPassword)).BeginInit();
            this.pTbUserName.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbConfirmationPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pTbNewPassword.SuspendLayout();
            this.pTbConfirmPassword.SuspendLayout();
            this.gbFirstLogin.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblLoginFailed
            // 
            this.lblLoginFailed.AutoSize = true;
            this.lblLoginFailed.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblLoginFailed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblLoginFailed.Location = new System.Drawing.Point(30, 406);
            this.lblLoginFailed.Name = "lblLoginFailed";
            this.lblLoginFailed.Size = new System.Drawing.Size(0, 20);
            this.lblLoginFailed.TabIndex = 22;
            this.lblLoginFailed.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.BackgroundImage = global::DVLD_Presentation.Properties.Resources.closeBlack32;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnClose.Location = new System.Drawing.Point(450, 12);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(36, 36);
            this.btnClose.TabIndex = 4;
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // tbPassword
            // 
            this.tbPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbPassword.Location = new System.Drawing.Point(2, 2);
            this.tbPassword.MaxLength = 32;
            this.tbPassword.Name = "tbPassword";
            this.tbPassword.Size = new System.Drawing.Size(214, 26);
            this.tbPassword.TabIndex = 1;
            this.tbPassword.UseSystemPasswordChar = true;
            // 
            // pTbPassword
            // 
            this.pTbPassword.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pTbPassword.BackColor = System.Drawing.Color.Black;
            this.pTbPassword.Controls.Add(this.tbPassword);
            this.pTbPassword.Location = new System.Drawing.Point(194, 179);
            this.pTbPassword.Margin = new System.Windows.Forms.Padding(2);
            this.pTbPassword.Name = "pTbPassword";
            this.pTbPassword.Size = new System.Drawing.Size(218, 31);
            this.pTbPassword.TabIndex = 24;
            // 
            // btnLogin
            // 
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnLogin.Image = global::DVLD_Presentation.Properties.Resources.sign_in_32;
            this.btnLogin.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogin.Location = new System.Drawing.Point(290, 239);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(122, 38);
            this.btnLogin.TabIndex = 3;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = true;
            // 
            // pbLogo
            // 
            this.pbLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbLogo.Image = global::DVLD_Presentation.Properties.Resources.DVLD_Logo1;
            this.pbLogo.Location = new System.Drawing.Point(138, 46);
            this.pbLogo.Name = "pbLogo";
            this.pbLogo.Size = new System.Drawing.Size(100, 100);
            this.pbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbLogo.TabIndex = 3;
            this.pbLogo.TabStop = false;
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVersion.ForeColor = System.Drawing.Color.Transparent;
            this.lblVersion.Location = new System.Drawing.Point(149, 354);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(79, 15);
            this.lblVersion.TabIndex = 8;
            this.lblVersion.Text = "Version 1.0";
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblLogin.ForeColor = System.Drawing.Color.Black;
            this.lblLogin.Location = new System.Drawing.Point(137, 73);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(231, 30);
            this.lblLogin.TabIndex = 8;
            this.lblLogin.Text = "Login to your account";
            // 
            // cbRememberMe
            // 
            this.cbRememberMe.AutoSize = true;
            this.cbRememberMe.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbRememberMe.Location = new System.Drawing.Point(194, 212);
            this.cbRememberMe.Name = "cbRememberMe";
            this.cbRememberMe.Size = new System.Drawing.Size(116, 21);
            this.cbRememberMe.TabIndex = 2;
            this.cbRememberMe.Text = "Remember Me";
            this.cbRememberMe.UseVisualStyleBackColor = true;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPassword.Location = new System.Drawing.Point(64, 184);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(86, 21);
            this.lblPassword.TabIndex = 8;
            this.lblPassword.Text = "Password:";
            // 
            // pbIconUserName
            // 
            this.pbIconUserName.BackgroundImage = global::DVLD_Presentation.Properties.Resources.Person_32;
            this.pbIconUserName.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbIconUserName.Location = new System.Drawing.Point(155, 141);
            this.pbIconUserName.Name = "pbIconUserName";
            this.pbIconUserName.Size = new System.Drawing.Size(32, 32);
            this.pbIconUserName.TabIndex = 18;
            this.pbIconUserName.TabStop = false;
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblUserName.Location = new System.Drawing.Point(56, 147);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(94, 21);
            this.lblUserName.TabIndex = 8;
            this.lblUserName.Text = "UserName:";
            // 
            // pbPassword
            // 
            this.pbPassword.BackgroundImage = global::DVLD_Presentation.Properties.Resources.Number_32;
            this.pbPassword.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbPassword.Location = new System.Drawing.Point(155, 178);
            this.pbPassword.Name = "pbPassword";
            this.pbPassword.Size = new System.Drawing.Size(32, 32);
            this.pbPassword.TabIndex = 15;
            this.pbPassword.TabStop = false;
            // 
            // pTbUserName
            // 
            this.pTbUserName.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pTbUserName.BackColor = System.Drawing.Color.Black;
            this.pTbUserName.Controls.Add(this.tbUserName);
            this.pTbUserName.Controls.Add(this.textBox2);
            this.pTbUserName.Location = new System.Drawing.Point(194, 142);
            this.pTbUserName.Margin = new System.Windows.Forms.Padding(2);
            this.pTbUserName.Name = "pTbUserName";
            this.pTbUserName.Size = new System.Drawing.Size(218, 31);
            this.pTbUserName.TabIndex = 23;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Elephant", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(34, 214);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblTitle.Size = new System.Drawing.Size(308, 100);
            this.lblTitle.TabIndex = 8;
            this.lblTitle.Text = "WELCOME TO\r\n DRIVING & VEHICLE\r\n LICENSE DEPARTMENT\r\n (DVLD) SYSTEM";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.UseMnemonic = false;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.splitContainer1.Panel1.CausesValidation = false;
            this.splitContainer1.Panel1.Controls.Add(this.pbLogo);
            this.splitContainer1.Panel1.Controls.Add(this.lblVersion);
            this.splitContainer1.Panel1.Controls.Add(this.lblTitle);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.BackColor = System.Drawing.Color.White;
            this.splitContainer1.Panel2.Controls.Add(this.gbFirstLogin);
            this.splitContainer1.Panel2.Controls.Add(this.pTbPassword);
            this.splitContainer1.Panel2.Controls.Add(this.lblLoginFailed);
            this.splitContainer1.Panel2.Controls.Add(this.btnClose);
            this.splitContainer1.Panel2.Controls.Add(this.btnLogin);
            this.splitContainer1.Panel2.Controls.Add(this.lblLogin);
            this.splitContainer1.Panel2.Controls.Add(this.cbRememberMe);
            this.splitContainer1.Panel2.Controls.Add(this.lblPassword);
            this.splitContainer1.Panel2.Controls.Add(this.pbIconUserName);
            this.splitContainer1.Panel2.Controls.Add(this.lblUserName);
            this.splitContainer1.Panel2.Controls.Add(this.pbPassword);
            this.splitContainer1.Panel2.Controls.Add(this.pTbUserName);
            this.splitContainer1.Size = new System.Drawing.Size(877, 491);
            this.splitContainer1.SplitterDistance = 375;
            this.splitContainer1.TabIndex = 9;
            this.splitContainer1.TabStop = false;
            // 
            // cbShowNewPassword
            // 
            this.cbShowNewPassword.AutoSize = true;
            this.cbShowNewPassword.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbShowNewPassword.Location = new System.Drawing.Point(299, 64);
            this.cbShowNewPassword.Name = "cbShowNewPassword";
            this.cbShowNewPassword.Size = new System.Drawing.Size(129, 24);
            this.cbShowNewPassword.TabIndex = 40;
            this.cbShowNewPassword.Text = "Show Password";
            this.cbShowNewPassword.UseVisualStyleBackColor = true;
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPassword.Location = new System.Drawing.Point(7, 95);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(152, 21);
            this.lblConfirmPassword.TabIndex = 44;
            this.lblConfirmPassword.Text = "Confirm Password:";
            // 
            // lblNewPassword
            // 
            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblNewPassword.Location = new System.Drawing.Point(34, 35);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Size = new System.Drawing.Size(125, 21);
            this.lblNewPassword.TabIndex = 45;
            this.lblNewPassword.Text = "New Password:";
            // 
            // pbConfirmationPassword
            // 
            this.pbConfirmationPassword.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pbConfirmationPassword.Image = global::DVLD_Presentation.Properties.Resources.Password_32;
            this.pbConfirmationPassword.Location = new System.Drawing.Point(161, 89);
            this.pbConfirmationPassword.Name = "pbConfirmationPassword";
            this.pbConfirmationPassword.Size = new System.Drawing.Size(32, 32);
            this.pbConfirmationPassword.TabIndex = 42;
            this.pbConfirmationPassword.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pictureBox1.Image = global::DVLD_Presentation.Properties.Resources.Password_32;
            this.pictureBox1.Location = new System.Drawing.Point(161, 29);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(32, 32);
            this.pictureBox1.TabIndex = 43;
            this.pictureBox1.TabStop = false;
            // 
            // tbNewPassword
            // 
            this.tbNewPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbNewPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNewPassword.Location = new System.Drawing.Point(2, 2);
            this.tbNewPassword.MaxLength = 40;
            this.tbNewPassword.Name = "tbNewPassword";
            this.tbNewPassword.Size = new System.Drawing.Size(214, 26);
            this.tbNewPassword.TabIndex = 46;
            // 
            // pTbNewPassword
            // 
            this.pTbNewPassword.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pTbNewPassword.BackColor = System.Drawing.Color.Black;
            this.pTbNewPassword.Controls.Add(this.tbNewPassword);
            this.pTbNewPassword.Location = new System.Drawing.Point(202, 30);
            this.pTbNewPassword.Margin = new System.Windows.Forms.Padding(2);
            this.pTbNewPassword.Name = "pTbNewPassword";
            this.pTbNewPassword.Size = new System.Drawing.Size(218, 31);
            this.pTbNewPassword.TabIndex = 47;
            // 
            // textBox2
            // 
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.Location = new System.Drawing.Point(2, -38);
            this.textBox2.MaxLength = 32;
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(214, 26);
            this.textBox2.TabIndex = 2;
            this.textBox2.UseSystemPasswordChar = true;
            // 
            // tbUserName
            // 
            this.tbUserName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbUserName.Location = new System.Drawing.Point(2, 2);
            this.tbUserName.MaxLength = 32;
            this.tbUserName.Name = "tbUserName";
            this.tbUserName.Size = new System.Drawing.Size(214, 26);
            this.tbUserName.TabIndex = 2;
            this.tbUserName.UseSystemPasswordChar = true;
            // 
            // pTbConfirmPassword
            // 
            this.pTbConfirmPassword.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pTbConfirmPassword.BackColor = System.Drawing.Color.Black;
            this.pTbConfirmPassword.Controls.Add(this.tbConfirmPassword);
            this.pTbConfirmPassword.Location = new System.Drawing.Point(202, 90);
            this.pTbConfirmPassword.Margin = new System.Windows.Forms.Padding(2);
            this.pTbConfirmPassword.Name = "pTbConfirmPassword";
            this.pTbConfirmPassword.Size = new System.Drawing.Size(218, 31);
            this.pTbConfirmPassword.TabIndex = 48;
            // 
            // gbFirstLogin
            // 
            this.gbFirstLogin.Controls.Add(this.btnSave);
            this.gbFirstLogin.Controls.Add(this.lblNewPassword);
            this.gbFirstLogin.Controls.Add(this.pTbConfirmPassword);
            this.gbFirstLogin.Controls.Add(this.cbShowNewPassword);
            this.gbFirstLogin.Controls.Add(this.pictureBox1);
            this.gbFirstLogin.Controls.Add(this.pbConfirmationPassword);
            this.gbFirstLogin.Controls.Add(this.pTbNewPassword);
            this.gbFirstLogin.Controls.Add(this.lblConfirmPassword);
            this.gbFirstLogin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbFirstLogin.Location = new System.Drawing.Point(15, 140);
            this.gbFirstLogin.Name = "gbFirstLogin";
            this.gbFirstLogin.Size = new System.Drawing.Size(466, 177);
            this.gbFirstLogin.TabIndex = 49;
            this.gbFirstLogin.TabStop = false;
            this.gbFirstLogin.Text = "First Login";
            this.gbFirstLogin.Enter += new System.EventHandler(this.gbFirstLogin_Enter);
            // 
            // tbConfirmPassword
            // 
            this.tbConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbConfirmPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbConfirmPassword.Location = new System.Drawing.Point(2, 2);
            this.tbConfirmPassword.MaxLength = 40;
            this.tbConfirmPassword.Name = "tbConfirmPassword";
            this.tbConfirmPassword.Size = new System.Drawing.Size(214, 26);
            this.tbConfirmPassword.TabIndex = 50;
            // 
            // btnSave
            // 
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnSave.Image = global::DVLD_Presentation.Properties.Resources.Save_32;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(298, 130);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(122, 38);
            this.btnSave.TabIndex = 49;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // frmLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(877, 491);
            this.ControlBox = false;
            this.Controls.Add(this.splitContainer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.IsMdiContainer = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.pTbPassword.ResumeLayout(false);
            this.pTbPassword.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIconUserName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPassword)).EndInit();
            this.pTbUserName.ResumeLayout(false);
            this.pTbUserName.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbConfirmationPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pTbNewPassword.ResumeLayout(false);
            this.pTbNewPassword.PerformLayout();
            this.pTbConfirmPassword.ResumeLayout(false);
            this.pTbConfirmPassword.PerformLayout();
            this.gbFirstLogin.ResumeLayout(false);
            this.gbFirstLogin.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblLoginFailed;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TextBox tbPassword;
        private System.Windows.Forms.Panel pTbPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.PictureBox pbLogo;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.CheckBox cbRememberMe;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.PictureBox pbIconUserName;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.PictureBox pbPassword;
        private System.Windows.Forms.Panel pTbUserName;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.CheckBox cbShowNewPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.PictureBox pbConfirmationPassword;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox tbNewPassword;
        private System.Windows.Forms.Panel pTbNewPassword;
        private System.Windows.Forms.TextBox tbUserName;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Panel pTbConfirmPassword;
        private System.Windows.Forms.GroupBox gbFirstLogin;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox tbConfirmPassword;
    }
}
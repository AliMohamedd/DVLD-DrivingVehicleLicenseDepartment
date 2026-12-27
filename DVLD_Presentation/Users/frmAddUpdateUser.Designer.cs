namespace DVLD_Presentation.Users
{
    partial class frmAddUpdateUser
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddUpdateUser));
            this.lblSaveFailed = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.tcAddEditUser = new System.Windows.Forms.TabControl();
            this.tpPersonalInfo = new System.Windows.Forms.TabPage();
            this.ctrlPersonCardWithSearch1 = new DVLD_Presentation.People.Controls.ctrlPersonCardWithSearch();
            this.btnNext = new System.Windows.Forms.Button();
            this.tpLoginInfo = new System.Windows.Forms.TabPage();
            this.btnGeneratePassword = new System.Windows.Forms.Button();
            this.tbConfirmPassword = new System.Windows.Forms.TextBox();
            this.cbShowPassword = new System.Windows.Forms.CheckBox();
            this.btnBack = new System.Windows.Forms.Button();
            this.cbIsActive = new System.Windows.Forms.CheckBox();
            this.tbPassword = new System.Windows.Forms.TextBox();
            this.tbUserName = new System.Windows.Forms.TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.pbIconUserName = new System.Windows.Forms.PictureBox();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblUserIdValue = new System.Windows.Forms.Label();
            this.pbConfirmationPassword = new System.Windows.Forms.PictureBox();
            this.pbPassword = new System.Windows.Forms.PictureBox();
            this.PbIconID = new System.Windows.Forms.PictureBox();
            this.lblUserID = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.epValidateInput = new System.Windows.Forms.ErrorProvider(this.components);
            this.tcAddEditUser.SuspendLayout();
            this.tpPersonalInfo.SuspendLayout();
            this.tpLoginInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbIconUserName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbConfirmationPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbIconID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.epValidateInput)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSaveFailed
            // 
            resources.ApplyResources(this.lblSaveFailed, "lblSaveFailed");
            this.lblSaveFailed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblSaveFailed.Name = "lblSaveFailed";
            // 
            // btnSave
            // 
            this.btnSave.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.Image = global::DVLD_Presentation.Properties.Resources.Save_32;
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.CausesValidation = false;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.Image = global::DVLD_Presentation.Properties.Resources.Close_32;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // tcAddEditUser
            // 
            this.tcAddEditUser.Controls.Add(this.tpPersonalInfo);
            this.tcAddEditUser.Controls.Add(this.tpLoginInfo);
            this.tcAddEditUser.Cursor = System.Windows.Forms.Cursors.Arrow;
            resources.ApplyResources(this.tcAddEditUser, "tcAddEditUser");
            this.tcAddEditUser.Name = "tcAddEditUser";
            this.tcAddEditUser.SelectedIndex = 0;
            this.tcAddEditUser.Selecting += new System.Windows.Forms.TabControlCancelEventHandler(this.tcAddEditUser_Selecting);
            // 
            // tpPersonalInfo
            // 
            this.tpPersonalInfo.BackColor = System.Drawing.Color.White;
            this.tpPersonalInfo.Controls.Add(this.ctrlPersonCardWithSearch1);
            this.tpPersonalInfo.Controls.Add(this.btnNext);
            resources.ApplyResources(this.tpPersonalInfo, "tpPersonalInfo");
            this.tpPersonalInfo.Name = "tpPersonalInfo";
            // 
            // ctrlPersonCardWithSearch1
            // 
            resources.ApplyResources(this.ctrlPersonCardWithSearch1, "ctrlPersonCardWithSearch1");
            this.ctrlPersonCardWithSearch1.BackColor = System.Drawing.Color.White;
            this.ctrlPersonCardWithSearch1.FilterEnabled = true;
            this.ctrlPersonCardWithSearch1.Name = "ctrlPersonCardWithSearch1";
            this.ctrlPersonCardWithSearch1.ShowAddPerson = true;
            // 
            // btnNext
            // 
            this.btnNext.CausesValidation = false;
            resources.ApplyResources(this.btnNext, "btnNext");
            this.btnNext.Image = global::DVLD_Presentation.Properties.Resources.Next_32;
            this.btnNext.Name = "btnNext";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // tpLoginInfo
            // 
            this.tpLoginInfo.BackColor = System.Drawing.Color.White;
            this.tpLoginInfo.Controls.Add(this.btnGeneratePassword);
            this.tpLoginInfo.Controls.Add(this.tbConfirmPassword);
            this.tpLoginInfo.Controls.Add(this.cbShowPassword);
            this.tpLoginInfo.Controls.Add(this.btnBack);
            this.tpLoginInfo.Controls.Add(this.cbIsActive);
            this.tpLoginInfo.Controls.Add(this.tbPassword);
            this.tpLoginInfo.Controls.Add(this.tbUserName);
            this.tpLoginInfo.Controls.Add(this.lblConfirmPassword);
            this.tpLoginInfo.Controls.Add(this.lblPassword);
            this.tpLoginInfo.Controls.Add(this.pbIconUserName);
            this.tpLoginInfo.Controls.Add(this.lblUserName);
            this.tpLoginInfo.Controls.Add(this.lblUserIdValue);
            this.tpLoginInfo.Controls.Add(this.pbConfirmationPassword);
            this.tpLoginInfo.Controls.Add(this.pbPassword);
            this.tpLoginInfo.Controls.Add(this.PbIconID);
            this.tpLoginInfo.Controls.Add(this.lblUserID);
            resources.ApplyResources(this.tpLoginInfo, "tpLoginInfo");
            this.tpLoginInfo.Name = "tpLoginInfo";
            // 
            // btnGeneratePassword
            // 
            resources.ApplyResources(this.btnGeneratePassword, "btnGeneratePassword");
            this.btnGeneratePassword.Image = global::DVLD_Presentation.Properties.Resources.Password_32;
            this.btnGeneratePassword.Name = "btnGeneratePassword";
            this.btnGeneratePassword.UseVisualStyleBackColor = true;
            this.btnGeneratePassword.Click += new System.EventHandler(this.btnGeneratePassword_Click);
            // 
            // tbConfirmPassword
            // 
            resources.ApplyResources(this.tbConfirmPassword, "tbConfirmPassword");
            this.tbConfirmPassword.Name = "tbConfirmPassword";
            this.tbConfirmPassword.UseSystemPasswordChar = true;
            this.tbConfirmPassword.Validating += new System.ComponentModel.CancelEventHandler(this.tbConfirmPassword_Validating);
            // 
            // cbShowPassword
            // 
            resources.ApplyResources(this.cbShowPassword, "cbShowPassword");
            this.cbShowPassword.Name = "cbShowPassword";
            this.cbShowPassword.UseVisualStyleBackColor = true;
            this.cbShowPassword.CheckedChanged += new System.EventHandler(this.cbShowPassword_CheckedChanged);
            // 
            // btnBack
            // 
            resources.ApplyResources(this.btnBack, "btnBack");
            this.btnBack.Image = global::DVLD_Presentation.Properties.Resources.Back_32;
            this.btnBack.Name = "btnBack";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // cbIsActive
            // 
            resources.ApplyResources(this.cbIsActive, "cbIsActive");
            this.cbIsActive.Name = "cbIsActive";
            this.cbIsActive.UseVisualStyleBackColor = true;
            // 
            // tbPassword
            // 
            resources.ApplyResources(this.tbPassword, "tbPassword");
            this.tbPassword.Name = "tbPassword";
            this.tbPassword.UseSystemPasswordChar = true;
            this.tbPassword.Validating += new System.ComponentModel.CancelEventHandler(this.tbPassword_Validating);
            // 
            // tbUserName
            // 
            resources.ApplyResources(this.tbUserName, "tbUserName");
            this.tbUserName.Name = "tbUserName";
            this.tbUserName.Validating += new System.ComponentModel.CancelEventHandler(this.tbUserName_Validating);
            // 
            // lblConfirmPassword
            // 
            resources.ApplyResources(this.lblConfirmPassword, "lblConfirmPassword");
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            // 
            // lblPassword
            // 
            resources.ApplyResources(this.lblPassword, "lblPassword");
            this.lblPassword.Name = "lblPassword";
            // 
            // pbIconUserName
            // 
            this.pbIconUserName.BackgroundImage = global::DVLD_Presentation.Properties.Resources.Person_32;
            resources.ApplyResources(this.pbIconUserName, "pbIconUserName");
            this.pbIconUserName.Name = "pbIconUserName";
            this.pbIconUserName.TabStop = false;
            // 
            // lblUserName
            // 
            resources.ApplyResources(this.lblUserName, "lblUserName");
            this.lblUserName.Name = "lblUserName";
            // 
            // lblUserIdValue
            // 
            resources.ApplyResources(this.lblUserIdValue, "lblUserIdValue");
            this.lblUserIdValue.Name = "lblUserIdValue";
            // 
            // pbConfirmationPassword
            // 
            resources.ApplyResources(this.pbConfirmationPassword, "pbConfirmationPassword");
            this.pbConfirmationPassword.Image = global::DVLD_Presentation.Properties.Resources.Password_32;
            this.pbConfirmationPassword.Name = "pbConfirmationPassword";
            this.pbConfirmationPassword.TabStop = false;
            // 
            // pbPassword
            // 
            resources.ApplyResources(this.pbPassword, "pbPassword");
            this.pbPassword.Image = global::DVLD_Presentation.Properties.Resources.Password_32;
            this.pbPassword.Name = "pbPassword";
            this.pbPassword.TabStop = false;
            // 
            // PbIconID
            // 
            resources.ApplyResources(this.PbIconID, "PbIconID");
            this.PbIconID.Image = global::DVLD_Presentation.Properties.Resources.Number_32;
            this.PbIconID.Name = "PbIconID";
            this.PbIconID.TabStop = false;
            // 
            // lblUserID
            // 
            resources.ApplyResources(this.lblUserID, "lblUserID");
            this.lblUserID.Name = "lblUserID";
            // 
            // lblTitle
            // 
            resources.ApplyResources(this.lblTitle, "lblTitle");
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblTitle.Name = "lblTitle";
            // 
            // epValidateInput
            // 
            this.epValidateInput.ContainerControl = this;
            // 
            // frmAddUpdateUser
            // 
            this.AcceptButton = this.btnSave;
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnClose;
            this.Controls.Add(this.lblSaveFailed);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.tcAddEditUser);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.KeyPreview = true;
            this.Name = "frmAddUpdateUser";
            this.Activated += new System.EventHandler(this.frmAddUpdateUser_Activated);
            this.Load += new System.EventHandler(this.frmAddUpdateUser_Load);
            this.tcAddEditUser.ResumeLayout(false);
            this.tpPersonalInfo.ResumeLayout(false);
            this.tpLoginInfo.ResumeLayout(false);
            this.tpLoginInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbIconUserName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbConfirmationPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbIconID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.epValidateInput)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSaveFailed;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TabControl tcAddEditUser;
        private System.Windows.Forms.TabPage tpPersonalInfo;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.TabPage tpLoginInfo;
        private System.Windows.Forms.TextBox tbConfirmPassword;
        private System.Windows.Forms.CheckBox cbShowPassword;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.CheckBox cbIsActive;
        private System.Windows.Forms.TextBox tbPassword;
        private System.Windows.Forms.TextBox tbUserName;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.PictureBox pbIconUserName;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserIdValue;
        private System.Windows.Forms.PictureBox pbConfirmationPassword;
        private System.Windows.Forms.PictureBox pbPassword;
        private System.Windows.Forms.PictureBox PbIconID;
        private System.Windows.Forms.Label lblUserID;
        private System.Windows.Forms.Label lblTitle;
        private People.Controls.ctrlPersonCardWithSearch ctrlPersonCardWithSearch1;
        private System.Windows.Forms.Button btnGeneratePassword;
        private System.Windows.Forms.ErrorProvider epValidateInput;
    }
}
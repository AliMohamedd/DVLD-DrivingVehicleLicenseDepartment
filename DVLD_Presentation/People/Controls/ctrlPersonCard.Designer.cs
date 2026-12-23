namespace DVLD_Presentation.People.Controls
{
    partial class ctrlPersonCard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbPersonInformation = new System.Windows.Forms.GroupBox();
            this.lnklblEditPersonInfo = new System.Windows.Forms.LinkLabel();
            this.lblCountry = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblDateOfBirth = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblAddressValue = new System.Windows.Forms.Label();
            this.lblCountryValue = new System.Windows.Forms.Label();
            this.lblEmailValue = new System.Windows.Forms.Label();
            this.lblPhoneValue = new System.Windows.Forms.Label();
            this.lblGendorValue = new System.Windows.Forms.Label();
            this.lblDateOfBirthValue = new System.Windows.Forms.Label();
            this.lblNationalNoValue = new System.Windows.Forms.Label();
            this.lblNameValue = new System.Windows.Forms.Label();
            this.lblPersonIdValue = new System.Windows.Forms.Label();
            this.lblPersonID = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblNationalNo = new System.Windows.Forms.Label();
            this.lblGendor = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.pbPersonImage = new System.Windows.Forms.PictureBox();
            this.pbIconCountry = new System.Windows.Forms.PictureBox();
            this.pbIconPhone = new System.Windows.Forms.PictureBox();
            this.pbIconCalender = new System.Windows.Forms.PictureBox();
            this.PbIconID = new System.Windows.Forms.PictureBox();
            this.pbIconAddress = new System.Windows.Forms.PictureBox();
            this.pbIconEmail = new System.Windows.Forms.PictureBox();
            this.pbIconGendor = new System.Windows.Forms.PictureBox();
            this.pbIconName = new System.Windows.Forms.PictureBox();
            this.pbIconNationalNo = new System.Windows.Forms.PictureBox();
            this.gbPersonInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbPersonImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIconCountry)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIconPhone)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIconCalender)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbIconID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIconAddress)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIconEmail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIconGendor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIconName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIconNationalNo)).BeginInit();
            this.SuspendLayout();
            // 
            // gbPersonInformation
            // 
            this.gbPersonInformation.BackColor = System.Drawing.Color.White;
            this.gbPersonInformation.Controls.Add(this.lnklblEditPersonInfo);
            this.gbPersonInformation.Controls.Add(this.pbPersonImage);
            this.gbPersonInformation.Controls.Add(this.pbIconCountry);
            this.gbPersonInformation.Controls.Add(this.pbIconPhone);
            this.gbPersonInformation.Controls.Add(this.pbIconCalender);
            this.gbPersonInformation.Controls.Add(this.lblCountry);
            this.gbPersonInformation.Controls.Add(this.lblPhone);
            this.gbPersonInformation.Controls.Add(this.lblDateOfBirth);
            this.gbPersonInformation.Controls.Add(this.lblAddress);
            this.gbPersonInformation.Controls.Add(this.PbIconID);
            this.gbPersonInformation.Controls.Add(this.pbIconAddress);
            this.gbPersonInformation.Controls.Add(this.lblAddressValue);
            this.gbPersonInformation.Controls.Add(this.lblCountryValue);
            this.gbPersonInformation.Controls.Add(this.lblEmailValue);
            this.gbPersonInformation.Controls.Add(this.lblPhoneValue);
            this.gbPersonInformation.Controls.Add(this.lblGendorValue);
            this.gbPersonInformation.Controls.Add(this.lblDateOfBirthValue);
            this.gbPersonInformation.Controls.Add(this.lblNationalNoValue);
            this.gbPersonInformation.Controls.Add(this.lblNameValue);
            this.gbPersonInformation.Controls.Add(this.lblPersonIdValue);
            this.gbPersonInformation.Controls.Add(this.pbIconEmail);
            this.gbPersonInformation.Controls.Add(this.lblPersonID);
            this.gbPersonInformation.Controls.Add(this.pbIconGendor);
            this.gbPersonInformation.Controls.Add(this.lblName);
            this.gbPersonInformation.Controls.Add(this.pbIconName);
            this.gbPersonInformation.Controls.Add(this.lblNationalNo);
            this.gbPersonInformation.Controls.Add(this.pbIconNationalNo);
            this.gbPersonInformation.Controls.Add(this.lblGendor);
            this.gbPersonInformation.Controls.Add(this.lblEmail);
            this.gbPersonInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbPersonInformation.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.gbPersonInformation.Location = new System.Drawing.Point(0, 0);
            this.gbPersonInformation.Name = "gbPersonInformation";
            this.gbPersonInformation.Size = new System.Drawing.Size(841, 245);
            this.gbPersonInformation.TabIndex = 0;
            this.gbPersonInformation.TabStop = false;
            this.gbPersonInformation.Text = "Person Information";
            // 
            // lnklblEditPersonInfo
            // 
            this.lnklblEditPersonInfo.AutoSize = true;
            this.lnklblEditPersonInfo.Location = new System.Drawing.Point(693, 32);
            this.lnklblEditPersonInfo.Name = "lnklblEditPersonInfo";
            this.lnklblEditPersonInfo.Size = new System.Drawing.Size(121, 20);
            this.lnklblEditPersonInfo.TabIndex = 20;
            this.lnklblEditPersonInfo.TabStop = true;
            this.lnklblEditPersonInfo.Text = "Edit Person Info";
            this.lnklblEditPersonInfo.Visible = false;
            this.lnklblEditPersonInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnklblEditPersonInfo_LinkClicked);
            // 
            // lblCountry
            // 
            this.lblCountry.AutoSize = true;
            this.lblCountry.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountry.Location = new System.Drawing.Point(434, 173);
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.Size = new System.Drawing.Size(62, 17);
            this.lblCountry.TabIndex = 36;
            this.lblCountry.Text = "Country:";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhone.Location = new System.Drawing.Point(445, 138);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(51, 17);
            this.lblPhone.TabIndex = 35;
            this.lblPhone.Text = "Phone:";
            // 
            // lblDateOfBirth
            // 
            this.lblDateOfBirth.AutoSize = true;
            this.lblDateOfBirth.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateOfBirth.Location = new System.Drawing.Point(402, 103);
            this.lblDateOfBirth.Name = "lblDateOfBirth";
            this.lblDateOfBirth.Size = new System.Drawing.Size(94, 17);
            this.lblDateOfBirth.TabIndex = 34;
            this.lblDateOfBirth.Text = "Date Of Birth:";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress.Location = new System.Drawing.Point(10, 208);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(61, 17);
            this.lblAddress.TabIndex = 33;
            this.lblAddress.Text = "Address:";
            // 
            // lblAddressValue
            // 
            this.lblAddressValue.AutoSize = true;
            this.lblAddressValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddressValue.Location = new System.Drawing.Point(161, 208);
            this.lblAddressValue.Name = "lblAddressValue";
            this.lblAddressValue.Size = new System.Drawing.Size(0, 17);
            this.lblAddressValue.TabIndex = 37;
            // 
            // lblCountryValue
            // 
            this.lblCountryValue.AutoSize = true;
            this.lblCountryValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountryValue.Location = new System.Drawing.Point(541, 173);
            this.lblCountryValue.Name = "lblCountryValue";
            this.lblCountryValue.Size = new System.Drawing.Size(0, 17);
            this.lblCountryValue.TabIndex = 31;
            // 
            // lblEmailValue
            // 
            this.lblEmailValue.AutoSize = true;
            this.lblEmailValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmailValue.Location = new System.Drawing.Point(161, 173);
            this.lblEmailValue.Name = "lblEmailValue";
            this.lblEmailValue.Size = new System.Drawing.Size(0, 17);
            this.lblEmailValue.TabIndex = 30;
            // 
            // lblPhoneValue
            // 
            this.lblPhoneValue.AutoSize = true;
            this.lblPhoneValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhoneValue.Location = new System.Drawing.Point(541, 138);
            this.lblPhoneValue.Name = "lblPhoneValue";
            this.lblPhoneValue.Size = new System.Drawing.Size(0, 17);
            this.lblPhoneValue.TabIndex = 32;
            // 
            // lblGendorValue
            // 
            this.lblGendorValue.AutoSize = true;
            this.lblGendorValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGendorValue.Location = new System.Drawing.Point(161, 138);
            this.lblGendorValue.Name = "lblGendorValue";
            this.lblGendorValue.Size = new System.Drawing.Size(0, 17);
            this.lblGendorValue.TabIndex = 28;
            // 
            // lblDateOfBirthValue
            // 
            this.lblDateOfBirthValue.AutoSize = true;
            this.lblDateOfBirthValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateOfBirthValue.Location = new System.Drawing.Point(541, 103);
            this.lblDateOfBirthValue.Name = "lblDateOfBirthValue";
            this.lblDateOfBirthValue.Size = new System.Drawing.Size(0, 17);
            this.lblDateOfBirthValue.TabIndex = 27;
            // 
            // lblNationalNoValue
            // 
            this.lblNationalNoValue.AutoSize = true;
            this.lblNationalNoValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNationalNoValue.Location = new System.Drawing.Point(161, 103);
            this.lblNationalNoValue.Name = "lblNationalNoValue";
            this.lblNationalNoValue.Size = new System.Drawing.Size(0, 17);
            this.lblNationalNoValue.TabIndex = 26;
            // 
            // lblNameValue
            // 
            this.lblNameValue.AutoSize = true;
            this.lblNameValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNameValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblNameValue.Location = new System.Drawing.Point(161, 68);
            this.lblNameValue.Name = "lblNameValue";
            this.lblNameValue.Size = new System.Drawing.Size(0, 17);
            this.lblNameValue.TabIndex = 25;
            // 
            // lblPersonIdValue
            // 
            this.lblPersonIdValue.AutoSize = true;
            this.lblPersonIdValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPersonIdValue.Location = new System.Drawing.Point(161, 36);
            this.lblPersonIdValue.Name = "lblPersonIdValue";
            this.lblPersonIdValue.Size = new System.Drawing.Size(33, 17);
            this.lblPersonIdValue.TabIndex = 24;
            this.lblPersonIdValue.Text = "N/A";
            // 
            // lblPersonID
            // 
            this.lblPersonID.AutoSize = true;
            this.lblPersonID.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPersonID.Location = new System.Drawing.Point(10, 37);
            this.lblPersonID.Name = "lblPersonID";
            this.lblPersonID.Size = new System.Drawing.Size(72, 17);
            this.lblPersonID.TabIndex = 23;
            this.lblPersonID.Text = "Person ID:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(10, 68);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(48, 17);
            this.lblName.TabIndex = 22;
            this.lblName.Text = "Name:";
            // 
            // lblNationalNo
            // 
            this.lblNationalNo.AutoSize = true;
            this.lblNationalNo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNationalNo.Location = new System.Drawing.Point(10, 103);
            this.lblNationalNo.Name = "lblNationalNo";
            this.lblNationalNo.Size = new System.Drawing.Size(87, 17);
            this.lblNationalNo.TabIndex = 21;
            this.lblNationalNo.Text = "National No:";
            // 
            // lblGendor
            // 
            this.lblGendor.AutoSize = true;
            this.lblGendor.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGendor.Location = new System.Drawing.Point(10, 138);
            this.lblGendor.Name = "lblGendor";
            this.lblGendor.Size = new System.Drawing.Size(58, 17);
            this.lblGendor.TabIndex = 29;
            this.lblGendor.Text = "Gendor:";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(10, 173);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(46, 17);
            this.lblEmail.TabIndex = 38;
            this.lblEmail.Text = "Email:";
            // 
            // pbPersonImage
            // 
            this.pbPersonImage.BackColor = System.Drawing.Color.White;
            this.pbPersonImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pbPersonImage.Location = new System.Drawing.Point(674, 77);
            this.pbPersonImage.Name = "pbPersonImage";
            this.pbPersonImage.Size = new System.Drawing.Size(150, 150);
            this.pbPersonImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbPersonImage.TabIndex = 48;
            this.pbPersonImage.TabStop = false;
            // 
            // pbIconCountry
            // 
            this.pbIconCountry.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pbIconCountry.Image = global::DVLD_Presentation.Properties.Resources.Country_32;
            this.pbIconCountry.Location = new System.Drawing.Point(500, 167);
            this.pbIconCountry.Name = "pbIconCountry";
            this.pbIconCountry.Size = new System.Drawing.Size(32, 32);
            this.pbIconCountry.TabIndex = 45;
            this.pbIconCountry.TabStop = false;
            // 
            // pbIconPhone
            // 
            this.pbIconPhone.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pbIconPhone.Image = global::DVLD_Presentation.Properties.Resources.Phone_32;
            this.pbIconPhone.Location = new System.Drawing.Point(500, 132);
            this.pbIconPhone.Name = "pbIconPhone";
            this.pbIconPhone.Size = new System.Drawing.Size(32, 32);
            this.pbIconPhone.TabIndex = 46;
            this.pbIconPhone.TabStop = false;
            // 
            // pbIconCalender
            // 
            this.pbIconCalender.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pbIconCalender.Image = global::DVLD_Presentation.Properties.Resources.Calendar_32;
            this.pbIconCalender.Location = new System.Drawing.Point(500, 97);
            this.pbIconCalender.Name = "pbIconCalender";
            this.pbIconCalender.Size = new System.Drawing.Size(32, 32);
            this.pbIconCalender.TabIndex = 47;
            this.pbIconCalender.TabStop = false;
            // 
            // PbIconID
            // 
            this.PbIconID.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.PbIconID.Image = global::DVLD_Presentation.Properties.Resources.Number_32;
            this.PbIconID.Location = new System.Drawing.Point(120, 28);
            this.PbIconID.Name = "PbIconID";
            this.PbIconID.Size = new System.Drawing.Size(32, 32);
            this.PbIconID.TabIndex = 39;
            this.PbIconID.TabStop = false;
            // 
            // pbIconAddress
            // 
            this.pbIconAddress.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pbIconAddress.Image = global::DVLD_Presentation.Properties.Resources.Address_32;
            this.pbIconAddress.Location = new System.Drawing.Point(120, 202);
            this.pbIconAddress.Name = "pbIconAddress";
            this.pbIconAddress.Size = new System.Drawing.Size(32, 32);
            this.pbIconAddress.TabIndex = 40;
            this.pbIconAddress.TabStop = false;
            // 
            // pbIconEmail
            // 
            this.pbIconEmail.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pbIconEmail.Image = global::DVLD_Presentation.Properties.Resources.Email_32;
            this.pbIconEmail.Location = new System.Drawing.Point(120, 167);
            this.pbIconEmail.Name = "pbIconEmail";
            this.pbIconEmail.Size = new System.Drawing.Size(32, 32);
            this.pbIconEmail.TabIndex = 41;
            this.pbIconEmail.TabStop = false;
            // 
            // pbIconGendor
            // 
            this.pbIconGendor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pbIconGendor.Image = global::DVLD_Presentation.Properties.Resources.Man_32;
            this.pbIconGendor.Location = new System.Drawing.Point(120, 132);
            this.pbIconGendor.Name = "pbIconGendor";
            this.pbIconGendor.Size = new System.Drawing.Size(32, 32);
            this.pbIconGendor.TabIndex = 42;
            this.pbIconGendor.TabStop = false;
            // 
            // pbIconName
            // 
            this.pbIconName.BackgroundImage = global::DVLD_Presentation.Properties.Resources.Person_32;
            this.pbIconName.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pbIconName.Location = new System.Drawing.Point(120, 62);
            this.pbIconName.Name = "pbIconName";
            this.pbIconName.Size = new System.Drawing.Size(32, 32);
            this.pbIconName.TabIndex = 43;
            this.pbIconName.TabStop = false;
            // 
            // pbIconNationalNo
            // 
            this.pbIconNationalNo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pbIconNationalNo.Image = global::DVLD_Presentation.Properties.Resources.Number_32;
            this.pbIconNationalNo.Location = new System.Drawing.Point(120, 97);
            this.pbIconNationalNo.Name = "pbIconNationalNo";
            this.pbIconNationalNo.Size = new System.Drawing.Size(32, 32);
            this.pbIconNationalNo.TabIndex = 44;
            this.pbIconNationalNo.TabStop = false;
            // 
            // ctrlPersonCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gbPersonInformation);
            this.Name = "ctrlPersonCard";
            this.Size = new System.Drawing.Size(841, 245);
            this.Load += new System.EventHandler(this.ctrlPersonCard_Load);
            this.gbPersonInformation.ResumeLayout(false);
            this.gbPersonInformation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbPersonImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIconCountry)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIconPhone)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIconCalender)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbIconID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIconAddress)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIconEmail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIconGendor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIconName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIconNationalNo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbPersonInformation;
        private System.Windows.Forms.LinkLabel lnklblEditPersonInfo;
        private System.Windows.Forms.PictureBox pbPersonImage;
        private System.Windows.Forms.PictureBox pbIconCountry;
        private System.Windows.Forms.PictureBox pbIconPhone;
        private System.Windows.Forms.PictureBox pbIconCalender;
        private System.Windows.Forms.Label lblCountry;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblDateOfBirth;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.PictureBox PbIconID;
        private System.Windows.Forms.PictureBox pbIconAddress;
        private System.Windows.Forms.Label lblAddressValue;
        private System.Windows.Forms.Label lblCountryValue;
        private System.Windows.Forms.Label lblEmailValue;
        private System.Windows.Forms.Label lblPhoneValue;
        private System.Windows.Forms.Label lblGendorValue;
        private System.Windows.Forms.Label lblDateOfBirthValue;
        private System.Windows.Forms.Label lblNationalNoValue;
        private System.Windows.Forms.Label lblNameValue;
        private System.Windows.Forms.Label lblPersonIdValue;
        private System.Windows.Forms.PictureBox pbIconEmail;
        private System.Windows.Forms.Label lblPersonID;
        private System.Windows.Forms.PictureBox pbIconGendor;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.PictureBox pbIconName;
        private System.Windows.Forms.Label lblNationalNo;
        private System.Windows.Forms.PictureBox pbIconNationalNo;
        private System.Windows.Forms.Label lblGendor;
        private System.Windows.Forms.Label lblEmail;
    }
}

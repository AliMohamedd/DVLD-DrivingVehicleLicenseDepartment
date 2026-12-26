namespace DVLD_Presentation.Users.Controls
{
    partial class ctrlUserCard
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
            this.gbLoginInformation = new System.Windows.Forms.GroupBox();
            this.ctrlPersonCard1 = new DVLD_Presentation.People.Controls.ctrlPersonCard();
            this.lblActivityStatusValue = new System.Windows.Forms.Label();
            this.lblUserNameValue = new System.Windows.Forms.Label();
            this.lblUserIdValue = new System.Windows.Forms.Label();
            this.lblActivity = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblUserID = new System.Windows.Forms.Label();
            this.gbLoginInformation.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbLoginInformation
            // 
            this.gbLoginInformation.Controls.Add(this.lblActivityStatusValue);
            this.gbLoginInformation.Controls.Add(this.lblUserNameValue);
            this.gbLoginInformation.Controls.Add(this.lblUserIdValue);
            this.gbLoginInformation.Controls.Add(this.lblActivity);
            this.gbLoginInformation.Controls.Add(this.lblUserName);
            this.gbLoginInformation.Controls.Add(this.lblUserID);
            this.gbLoginInformation.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gbLoginInformation.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.gbLoginInformation.Location = new System.Drawing.Point(0, 246);
            this.gbLoginInformation.Name = "gbLoginInformation";
            this.gbLoginInformation.Size = new System.Drawing.Size(841, 100);
            this.gbLoginInformation.TabIndex = 0;
            this.gbLoginInformation.TabStop = false;
            this.gbLoginInformation.Text = "Login Information";
            // 
            // ctrlPersonCard1
            // 
            this.ctrlPersonCard1.Location = new System.Drawing.Point(0, 0);
            this.ctrlPersonCard1.Name = "ctrlPersonCard1";
            this.ctrlPersonCard1.Size = new System.Drawing.Size(841, 245);
            this.ctrlPersonCard1.TabIndex = 1;
            // 
            // lblActivityStatusValue
            // 
            this.lblActivityStatusValue.AutoSize = true;
            this.lblActivityStatusValue.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblActivityStatusValue.Location = new System.Drawing.Point(714, 46);
            this.lblActivityStatusValue.Name = "lblActivityStatusValue";
            this.lblActivityStatusValue.Size = new System.Drawing.Size(0, 21);
            this.lblActivityStatusValue.TabIndex = 7;
            // 
            // lblUserNameValue
            // 
            this.lblUserNameValue.AutoSize = true;
            this.lblUserNameValue.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblUserNameValue.Location = new System.Drawing.Point(400, 46);
            this.lblUserNameValue.Name = "lblUserNameValue";
            this.lblUserNameValue.Size = new System.Drawing.Size(0, 21);
            this.lblUserNameValue.TabIndex = 8;
            // 
            // lblUserIdValue
            // 
            this.lblUserIdValue.AutoSize = true;
            this.lblUserIdValue.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblUserIdValue.Location = new System.Drawing.Point(195, 46);
            this.lblUserIdValue.Name = "lblUserIdValue";
            this.lblUserIdValue.Size = new System.Drawing.Size(0, 21);
            this.lblUserIdValue.TabIndex = 9;
            // 
            // lblActivity
            // 
            this.lblActivity.AutoSize = true;
            this.lblActivity.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblActivity.Location = new System.Drawing.Point(586, 46);
            this.lblActivity.Name = "lblActivity";
            this.lblActivity.Size = new System.Drawing.Size(124, 21);
            this.lblActivity.TabIndex = 4;
            this.lblActivity.Text = "Activity Status:";
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblUserName.Location = new System.Drawing.Point(300, 46);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(91, 21);
            this.lblUserName.TabIndex = 5;
            this.lblUserName.Text = "Username:";
            // 
            // lblUserID
            // 
            this.lblUserID.AutoSize = true;
            this.lblUserID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblUserID.Location = new System.Drawing.Point(120, 46);
            this.lblUserID.Name = "lblUserID";
            this.lblUserID.Size = new System.Drawing.Size(69, 21);
            this.lblUserID.TabIndex = 6;
            this.lblUserID.Text = "User ID:";
            // 
            // ctrlUserCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.ctrlPersonCard1);
            this.Controls.Add(this.gbLoginInformation);
            this.Name = "ctrlUserCard";
            this.Size = new System.Drawing.Size(841, 346);
            this.gbLoginInformation.ResumeLayout(false);
            this.gbLoginInformation.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbLoginInformation;
        private People.Controls.ctrlPersonCard ctrlPersonCard1;
        private System.Windows.Forms.Label lblActivityStatusValue;
        private System.Windows.Forms.Label lblUserNameValue;
        private System.Windows.Forms.Label lblUserIdValue;
        private System.Windows.Forms.Label lblActivity;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserID;
    }
}

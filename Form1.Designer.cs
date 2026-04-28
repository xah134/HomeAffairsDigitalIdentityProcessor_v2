namespace HomeAffairsDigitalIdentityProcessor
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtID = new System.Windows.Forms.TextBox();
            this.cmbCitizenship = new System.Windows.Forms.ComboBox();
            this.btnValidateID = new System.Windows.Forms.Button();
            this.btnGenerateProfile = new System.Windows.Forms.Button();
            this.txtSummary = new System.Windows.Forms.TextBox();
            this.lblValidationResult = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtName
            this.txtName.Location = new System.Drawing.Point(590, 180);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(300, 26);
            // 
            // txtID
            this.txtID.Location = new System.Drawing.Point(590, 240);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(300, 26);
            // 
            // cmbCitizenship
            this.cmbCitizenship.FormattingEnabled = true;
            this.cmbCitizenship.Items.AddRange(new object[] { "South African", "Permanent Resident", "Visitor" });
            this.cmbCitizenship.Location = new System.Drawing.Point(590, 310);
            this.cmbCitizenship.Name = "cmbCitizenship";
            this.cmbCitizenship.Size = new System.Drawing.Size(300, 28);
            // 
            // btnValidateID
            this.btnValidateID.BackColor = System.Drawing.Color.Green;
            this.btnValidateID.ForeColor = System.Drawing.Color.White;
            this.btnValidateID.Location = new System.Drawing.Point(670, 410);
            this.btnValidateID.Name = "btnValidateID";
            this.btnValidateID.Size = new System.Drawing.Size(130, 45);
            this.btnValidateID.Text = "Validate ID";
            this.btnValidateID.UseVisualStyleBackColor = false;
            this.btnValidateID.Click += new System.EventHandler(this.btnValidateID_Click);
            // 
            // btnGenerateProfile
            this.btnGenerateProfile.BackColor = System.Drawing.Color.Green;
            this.btnGenerateProfile.ForeColor = System.Drawing.Color.White;
            this.btnGenerateProfile.Location = new System.Drawing.Point(650, 890);
            this.btnGenerateProfile.Name = "btnGenerateProfile";
            this.btnGenerateProfile.Size = new System.Drawing.Size(160, 45);
            this.btnGenerateProfile.Text = "Generate profile";
            this.btnGenerateProfile.UseVisualStyleBackColor = false;
            this.btnGenerateProfile.Click += new System.EventHandler(this.btnGenerateProfile_Click);
            // 
            // txtSummary
            this.txtSummary.Location = new System.Drawing.Point(590, 600);
            this.txtSummary.Multiline = true;
            this.txtSummary.Name = "txtSummary";
            this.txtSummary.ReadOnly = true;
            this.txtSummary.Size = new System.Drawing.Size(300, 250);
            // 
            // lblValidationResult
            this.lblValidationResult.AutoSize = true;
            this.lblValidationResult.Location = new System.Drawing.Point(590, 500);
            this.lblValidationResult.Name = "lblValidationResult";
            this.lblValidationResult.Size = new System.Drawing.Size(0, 20);
            // 
            // label1
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(400, 180);
            this.label1.Text = "Enter your Name:";
            // 
            // label2
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(400, 240);
            this.label2.Text = "Enter your ID:";
            // 
            // label3
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(400, 310);
            this.label3.Text = "Choose your Citizen:";
            // 
            // label4
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Green;
            this.label4.Location = new System.Drawing.Point(400, 50);
            this.label4.Text = "Home Affairs Digital Identity Processor";
            // 
            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(180)))), ((int)(((byte)(130)))));
            this.ClientSize = new System.Drawing.Size(950, 980);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblValidationResult);
            this.Controls.Add(this.txtSummary);
            this.Controls.Add(this.btnGenerateProfile);
            this.Controls.Add(this.btnValidateID);
            this.Controls.Add(this.cmbCitizenship);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.txtName);
            this.Name = "Form1";
            this.Text = "Home Affairs Digital Identity Processor";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.ComboBox cmbCitizenship;
        private System.Windows.Forms.Button btnValidateID;
        private System.Windows.Forms.Button btnGenerateProfile;
        private System.Windows.Forms.TextBox txtSummary;
        private System.Windows.Forms.Label lblValidationResult;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}

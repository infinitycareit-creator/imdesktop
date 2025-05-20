namespace IMIDesktopApp
{
    partial class Login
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
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnsubmit = new System.Windows.Forms.Button();
            this.txtBiometricid = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.syncData = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.btnNew = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(197, 303);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 20);
            this.lblStatus.TabIndex = 7;
            // 
            // btnsubmit
            // 
            this.btnsubmit.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnsubmit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnsubmit.Location = new System.Drawing.Point(197, 242);
            this.btnsubmit.Name = "btnsubmit";
            this.btnsubmit.Size = new System.Drawing.Size(120, 30);
            this.btnsubmit.TabIndex = 6;
            this.btnsubmit.Text = "SUBMIT";
            this.btnsubmit.UseVisualStyleBackColor = false;
            this.btnsubmit.Click += new System.EventHandler(this.btnsubmit_Click);
            // 
            // txtBiometricid
            // 
            this.txtBiometricid.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.txtBiometricid.Location = new System.Drawing.Point(197, 175);
            this.txtBiometricid.Multiline = true;
            this.txtBiometricid.Name = "txtBiometricid";
            this.txtBiometricid.Size = new System.Drawing.Size(407, 44);
            this.txtBiometricid.TabIndex = 5;
            this.txtBiometricid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.label1.Location = new System.Drawing.Point(291, 127);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(201, 24);
            this.label1.TabIndex = 4;
            this.label1.Text = "Enter user biometric ID";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // syncData
            // 
            this.syncData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.syncData.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.syncData.Location = new System.Drawing.Point(338, 242);
            this.syncData.Name = "syncData";
            this.syncData.Size = new System.Drawing.Size(138, 30);
            this.syncData.TabIndex = 8;
            this.syncData.Text = "Sync Data";
            this.syncData.UseVisualStyleBackColor = false;
            this.syncData.Click += new System.EventHandler(this.syncData_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(203, 374);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(401, 23);
            this.progressBar1.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBar1.TabIndex = 9;
            this.progressBar1.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnNew.Location = new System.Drawing.Point(492, 242);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(112, 30);
            this.btnNew.TabIndex = 10;
            this.btnNew.Text = "New user";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.syncData);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnsubmit);
            this.Controls.Add(this.txtBiometricid);
            this.Controls.Add(this.label1);
            this.Name = "Login";
            this.Text = "Login";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnsubmit;
        private System.Windows.Forms.TextBox txtBiometricid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button syncData;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button btnNew;
    }
}
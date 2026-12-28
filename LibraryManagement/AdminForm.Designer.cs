namespace LibraryManagement
{
    partial class AdminForm
    {
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminForm));
            this.btnLibrarian = new System.Windows.Forms.Button();
            this.btnAccountant = new System.Windows.Forms.Button();
            this.btnMember = new System.Windows.Forms.Button();
            this.btnNotice = new System.Windows.Forms.Button();
            this.btnPassword = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLibrarian
            // 
            this.btnLibrarian.BackColor = System.Drawing.Color.White;
            this.btnLibrarian.Location = new System.Drawing.Point(23, 12);
            this.btnLibrarian.Name = "btnLibrarian";
            this.btnLibrarian.Size = new System.Drawing.Size(135, 41);
            this.btnLibrarian.TabIndex = 0;
            this.btnLibrarian.Text = "Manage Librarian";
            this.btnLibrarian.UseVisualStyleBackColor = false;
            this.btnLibrarian.Click += new System.EventHandler(this.btnLibrarian_Click);
            // 
            // btnAccountant
            // 
            this.btnAccountant.Location = new System.Drawing.Point(23, 145);
            this.btnAccountant.Name = "btnAccountant";
            this.btnAccountant.Size = new System.Drawing.Size(135, 39);
            this.btnAccountant.TabIndex = 1;
            this.btnAccountant.Text = "Manage Accountant";
            this.btnAccountant.Click += new System.EventHandler(this.btnAccountant_Click);
            // 
            // btnMember
            // 
            this.btnMember.Location = new System.Drawing.Point(23, 78);
            this.btnMember.Name = "btnMember";
            this.btnMember.Size = new System.Drawing.Size(135, 41);
            this.btnMember.TabIndex = 2;
            this.btnMember.Text = "Manage Member";
            this.btnMember.Click += new System.EventHandler(this.btnMember_Click);
            // 
            // btnNotice
            // 
            this.btnNotice.Location = new System.Drawing.Point(23, 211);
            this.btnNotice.Name = "btnNotice";
            this.btnNotice.Size = new System.Drawing.Size(135, 36);
            this.btnNotice.TabIndex = 3;
            this.btnNotice.Text = "Manage Notice";
            this.btnNotice.Click += new System.EventHandler(this.btnNotice_Click);
            // 
            // btnPassword
            // 
            this.btnPassword.Location = new System.Drawing.Point(23, 272);
            this.btnPassword.Name = "btnPassword";
            this.btnPassword.Size = new System.Drawing.Size(135, 38);
            this.btnPassword.TabIndex = 4;
            this.btnPassword.Text = "Change Password";
            this.btnPassword.Click += new System.EventHandler(this.btnPassword_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(12, 336);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(163, 36);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text = "Logout";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(210, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(486, 394);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // AdminForm
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(708, 418);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnLibrarian);
            this.Controls.Add(this.btnAccountant);
            this.Controls.Add(this.btnMember);
            this.Controls.Add(this.btnNotice);
            this.Controls.Add(this.btnPassword);
            this.Controls.Add(this.btnLogout);
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Button btnLibrarian, btnAccountant, btnMember, btnNotice, btnPassword, btnLogout;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
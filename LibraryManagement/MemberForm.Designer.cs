namespace LibraryManagement
{
    partial class MemberForm
    {
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MemberForm));
            this.btnProfile = new System.Windows.Forms.Button();
            this.btnBooks = new System.Windows.Forms.Button();
            this.btnMyBooks = new System.Windows.Forms.Button();
            this.btnFine = new System.Windows.Forms.Button();
            this.btnNotice = new System.Windows.Forms.Button();
            this.btnPassword = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnProfile
            // 
            this.btnProfile.Location = new System.Drawing.Point(12, 12);
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Size = new System.Drawing.Size(188, 45);
            this.btnProfile.TabIndex = 0;
            this.btnProfile.Text = "My Profile";
            this.btnProfile.Click += new System.EventHandler(this.btnProfile_Click);
            // 
            // btnBooks
            // 
            this.btnBooks.Location = new System.Drawing.Point(12, 73);
            this.btnBooks.Name = "btnBooks";
            this.btnBooks.Size = new System.Drawing.Size(188, 47);
            this.btnBooks.TabIndex = 1;
            this.btnBooks.Text = "Books";
            this.btnBooks.Click += new System.EventHandler(this.btnBooks_Click);
            // 
            // btnMyBooks
            // 
            this.btnMyBooks.Location = new System.Drawing.Point(12, 135);
            this.btnMyBooks.Name = "btnMyBooks";
            this.btnMyBooks.Size = new System.Drawing.Size(188, 47);
            this.btnMyBooks.TabIndex = 2;
            this.btnMyBooks.Text = "My Books";
            this.btnMyBooks.Click += new System.EventHandler(this.btnMyBooks_Click);
            // 
            // btnFine
            // 
            this.btnFine.Location = new System.Drawing.Point(12, 204);
            this.btnFine.Name = "btnFine";
            this.btnFine.Size = new System.Drawing.Size(188, 37);
            this.btnFine.TabIndex = 3;
            this.btnFine.Text = "Fine && Payment";
            this.btnFine.Click += new System.EventHandler(this.btnFine_Click);
            // 
            // btnNotice
            // 
            this.btnNotice.Location = new System.Drawing.Point(8, 351);
            this.btnNotice.Name = "btnNotice";
            this.btnNotice.Size = new System.Drawing.Size(192, 45);
            this.btnNotice.TabIndex = 4;
            this.btnNotice.Text = "Notice";
            this.btnNotice.Click += new System.EventHandler(this.btnNotice_Click);
            // 
            // btnPassword
            // 
            this.btnPassword.Location = new System.Drawing.Point(8, 275);
            this.btnPassword.Name = "btnPassword";
            this.btnPassword.Size = new System.Drawing.Size(196, 47);
            this.btnPassword.TabIndex = 5;
            this.btnPassword.Text = "Change Password";
            this.btnPassword.Click += new System.EventHandler(this.btnPassword_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(2, 427);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(198, 35);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "Logout";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(226, 6);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(482, 477);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // MemberForm
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(720, 486);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnProfile);
            this.Controls.Add(this.btnBooks);
            this.Controls.Add(this.btnMyBooks);
            this.Controls.Add(this.btnFine);
            this.Controls.Add(this.btnNotice);
            this.Controls.Add(this.btnPassword);
            this.Controls.Add(this.btnLogout);
            this.Name = "MemberForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Member Dashboard";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Button btnProfile, btnBooks, btnMyBooks, btnFine, btnNotice, btnPassword, btnLogout;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
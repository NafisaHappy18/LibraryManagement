using System;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            cmbRole.SelectedIndex = 0;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                var t = Db.Query("SELECT UserId FROM Users WHERE Email=@0 AND Password=@1 AND Role=@2 AND IsActive=1",
                    txtEmail.Text.Trim(), txtPassword.Text, cmbRole.Text);
                if (t.Rows.Count == 0) { MessageBox.Show("Invalid email, password or role."); return; }

                int id = (int)t.Rows[0][0];
                Form dashboard = null;
                if (cmbRole.Text == "Admin") dashboard = new AdminForm(id);
                else if (cmbRole.Text == "Member") dashboard = new MemberForm(id);
                if (dashboard == null) { MessageBox.Show("This dashboard is not available yet."); return; }

                txtPassword.Clear();
                Hide();
                dashboard.ShowDialog();
                Show();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); Show(); }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            new RegisterForm().ShowDialog();
        }
    }
}
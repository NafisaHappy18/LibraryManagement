using System;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            dtpBirth.MaxDate = DateTime.Today;
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "" || !txtEmail.Text.Contains("@") || txtPassword.Text == "" ||
                txtAddress.Text.Trim() == "" || cmbDepartment.SelectedIndex < 0 || (!rbMale.Checked && !rbFemale.Checked))
            {
                MessageBox.Show("fill all field");
                return;
            }
            try
            {
                Db.Exec("INSERT INTO Users(Name,Email,Password,Role,DateOfBirth,Address,Department,Gender) " +
                    "VALUES(@0,@1,@2,'Member',@3,@4,@5,@6)",
                    txtName.Text.Trim(), txtEmail.Text.Trim(), txtPassword.Text, dtpBirth.Value.Date,
                    txtAddress.Text.Trim(), cmbDepartment.Text, rbMale.Checked ? "Male" : "Female");
                MessageBox.Show("Registration successful");
                Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
namespace LibraryManagement
{
    partial class ViewNoticeForm
    {
        private void InitializeComponent()
        {
            this.grid = new System.Windows.Forms.DataGridView();
            this.SuspendLayout();

            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.ReadOnly = true;
            this.grid.AllowUserToAddRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.ClientSize = new System.Drawing.Size(800, 400);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "View Notice";
            this.Controls.Add(this.grid);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView grid;
    }
}
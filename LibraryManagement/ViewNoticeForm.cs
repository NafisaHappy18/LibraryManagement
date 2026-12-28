using System;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class ViewNoticeForm : Form
    {
        public ViewNoticeForm()
        {
            InitializeComponent();
            Load += (s, e) =>
            {
                try { grid.DataSource = Db.Query("SELECT Title, Details, NoticeDate FROM Notices ORDER BY NoticeId DESC"); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            };
        }
    }
}
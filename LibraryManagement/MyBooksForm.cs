using System;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class MyBooksForm : Form
    {
        readonly int memberId;
        const string From = " FROM Issues i JOIN Books b ON b.BookId=i.BookId WHERE i.MemberId=@0 AND ";

        public MyBooksForm(int id)
        {
            InitializeComponent();
            memberId = id;
            Load += btnIssued_Click;
        }

        void Show(string sql)
        {
            try { grid.DataSource = Db.Query(sql, memberId); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnIssued_Click(object sender, EventArgs e)
        {
            Show("SELECT i.IssueId, b.Title, b.Author, i.IssueDate, i.DueDate, i.Renewed" + From + "i.ReturnDate IS NULL");
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            Show("SELECT b.Title, i.IssueDate, i.DueDate, i.ReturnDate, i.Fine" + From + "i.ReturnDate IS NOT NULL");
        }

        bool BookSelected()
        {
            if (grid.CurrentRow != null && grid.Columns.Contains("Renewed")) return true;
            MessageBox.Show("Open My Borrowed Books and select a book.");
            return false;
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            if (!BookSelected()) return;
            try
            {
                int n = Db.Exec("UPDATE Issues SET DueDate=DATEADD(day,7,DueDate), Renewed=1 " +
                    "WHERE IssueId=@0 AND MemberId=@1 AND Renewed=0 AND ReturnDate IS NULL " +
                    "AND DueDate>=CAST(GETDATE() AS DATE)", grid.CurrentRow.Cells["IssueId"].Value, memberId);
                MessageBox.Show(n > 0 ? "Renewed for 7 more days." : "Already renewed or overdue.");
                btnIssued_Click(sender, e);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (!BookSelected()) return;
            if (MessageBox.Show("Return this book?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {

                int n = Db.Exec("SET XACT_ABORT ON; BEGIN TRAN; DECLARE @b INT; " +
                    "SELECT @b=BookId FROM Issues WHERE IssueId=@0; " +
                    "UPDATE Issues SET ReturnDate=GETDATE(), Fine=CASE WHEN DATEDIFF(day,DueDate,GETDATE())>0 " +
                    "THEN DATEDIFF(day,DueDate,GETDATE())*5 ELSE 0 END " +
                    "WHERE IssueId=@0 AND MemberId=@1 AND ReturnDate IS NULL; " +
                    "IF @@ROWCOUNT=1 UPDATE Books SET Quantity=Quantity+1 WHERE BookId=@b; COMMIT",
                    grid.CurrentRow.Cells["IssueId"].Value, memberId);
                MessageBox.Show(n > 0 ? "Book returned successfully." : "Return failed.");
                btnIssued_Click(sender, e);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
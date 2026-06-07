using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using HostelAllocationSystem.Database;
using HostelAllocationSystem.Helpers;

namespace HostelAllocationSystem.Forms
{
    public class ComplaintForm : Form
    {
        private ComboBox cmbStudent;
        private TextBox txtDesc;
        private Button btnAdd, btnResolve;
        private DataGridView dgv;

        public ComplaintForm() { InitializeComponent(); LoadData(); }

        private void InitializeComponent()
        {
            NeonTheme.ApplyForm(this);
            this.Size = new Size(980, 720);

            Label lbl = NeonTheme.CreateLabel("📢 COMPLAINT MANAGEMENT", NeonTheme.NeonPink, new Font("Segoe UI", 16, FontStyle.Bold));
            lbl.Location = new Point(20, 15);
            this.Controls.Add(lbl);

            Panel p = NeonTheme.CreateCard(20, 55, 940, 130);
            p.Paint += (s, e) => { using (Pen pen = new Pen(NeonTheme.NeonPink, 1)) e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1); };
            this.Controls.Add(p);

            Label l1 = NeonTheme.CreateLabel("Student", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l1.Location = new Point(10, 10); p.Controls.Add(l1);
            cmbStudent = new ComboBox { Location = new Point(10, 28), Size = new Size(220, 28), BackColor = Color.FromArgb(25, 25, 35), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            p.Controls.Add(cmbStudent);

            Label l2 = NeonTheme.CreateLabel("Complaint Description", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l2.Location = new Point(240, 10); p.Controls.Add(l2);
            txtDesc = NeonTheme.CreateNeonTextBox();
            txtDesc.Location = new Point(240, 28); txtDesc.Size = new Size(480, 28); p.Controls.Add(txtDesc);

            btnAdd = NeonTheme.CreateNeonButton("➕ SUBMIT", NeonTheme.NeonPink);
            btnAdd.Location = new Point(10, 80); btnAdd.Size = new Size(130, 32);
            btnAdd.Click += (s, e) => {
                if (cmbStudent.SelectedValue == null || string.IsNullOrEmpty(txtDesc.Text)) return;
                DatabaseHelper.ExecuteNonQuery("INSERT INTO Complaint (StudentID,Description,Date,Status) VALUES (@s,@d,GETDATE(),'Pending')",
                    new[] { new SqlParameter("@s", cmbStudent.SelectedValue), new SqlParameter("@d", txtDesc.Text) });
                MessageBox.Show("✅ Complaint submitted!"); txtDesc.Text = ""; LoadData();
            };
            p.Controls.Add(btnAdd);

            btnResolve = NeonTheme.CreateNeonButton("✅ RESOLVE", NeonTheme.NeonGreen);
            btnResolve.Location = new Point(150, 80); btnResolve.Size = new Size(130, 32);
            btnResolve.Click += (s, e) => {
                if (dgv.SelectedRows.Count == 0) return;
                int cid = Convert.ToInt32(dgv.SelectedRows[0].Cells[0].Value);
                DatabaseHelper.ExecuteNonQuery("UPDATE Complaint SET Status='Resolved' WHERE ComplaintID=@id", new[] { new SqlParameter("@id", cid) });
                MessageBox.Show("✅ Marked resolved!"); LoadData();
            };
            p.Controls.Add(btnResolve);

            dgv = NeonTheme.CreateNeonGrid();
            dgv.Location = new Point(20, 195);
            dgv.Size = new Size(940, 500);
            this.Controls.Add(dgv);
        }

        private void LoadData()
        {
            var st = DatabaseHelper.ExecuteQuery("SELECT StudentID, Name FROM Student");
            cmbStudent.DataSource = st; cmbStudent.DisplayMember = "Name"; cmbStudent.ValueMember = "StudentID";
            dgv.DataSource = DatabaseHelper.ExecuteQuery("SELECT c.ComplaintID, s.Name AS Student, c.Description, c.Date, c.Status FROM Complaint c JOIN Student s ON c.StudentID=s.StudentID ORDER BY c.ComplaintID DESC");
        }
    }
}
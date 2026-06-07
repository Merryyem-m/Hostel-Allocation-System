using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using HostelAllocationSystem.Database;
using HostelAllocationSystem.Helpers;

namespace HostelAllocationSystem.Forms
{
    public class FeeForm : Form
    {
        private ComboBox cmbStudent, cmbStatus;
        private TextBox txtMonth, txtAmount;
        private Button btnAdd, btnMarkPaid;
        private DataGridView dgv;

        public FeeForm() { InitializeComponent(); LoadData(); }

        private void InitializeComponent()
        {
            NeonTheme.ApplyForm(this);
            this.Size = new Size(980, 720);

            Label lbl = NeonTheme.CreateLabel("💰 FEE MANAGEMENT", NeonTheme.NeonGreen, new Font("Segoe UI", 16, FontStyle.Bold));
            lbl.Location = new Point(20, 15);
            this.Controls.Add(lbl);

            Panel p = NeonTheme.CreateCard(20, 55, 940, 120);
            p.Paint += (s, e) => { using (Pen pen = new Pen(NeonTheme.NeonGreen, 1)) e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1); };
            this.Controls.Add(p);

            Label l1 = NeonTheme.CreateLabel("Student", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l1.Location = new Point(10, 10); p.Controls.Add(l1);
            cmbStudent = new ComboBox { Location = new Point(10, 28), Size = new Size(220, 28), BackColor = Color.FromArgb(25, 25, 35), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            p.Controls.Add(cmbStudent);

            Label l2 = NeonTheme.CreateLabel("Month (e.g. May 2026)", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l2.Location = new Point(240, 10); p.Controls.Add(l2);
            txtMonth = NeonTheme.CreateNeonTextBox();
            txtMonth.Location = new Point(240, 28); txtMonth.Size = new Size(170, 28); p.Controls.Add(txtMonth);

            Label l3 = NeonTheme.CreateLabel("Amount (PKR)", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l3.Location = new Point(420, 10); p.Controls.Add(l3);
            txtAmount = NeonTheme.CreateNeonTextBox();
            txtAmount.Location = new Point(420, 28); txtAmount.Size = new Size(140, 28); p.Controls.Add(txtAmount);

            btnAdd = NeonTheme.CreateNeonButton("➕ ADD FEE", NeonTheme.NeonGreen);
            btnAdd.Location = new Point(10, 72); btnAdd.Size = new Size(130, 32);
            btnAdd.Click += (s, e) => {
                if (cmbStudent.SelectedValue == null) return;
                DatabaseHelper.ExecuteNonQuery("INSERT INTO Fee (StudentID,Month,Amount,Status) VALUES (@s,@m,@a,'Unpaid')",
                    new[] { new SqlParameter("@s", cmbStudent.SelectedValue), new SqlParameter("@m", txtMonth.Text), new SqlParameter("@a", txtAmount.Text) });
                MessageBox.Show("✅ Fee record added!"); LoadData();
            };
            p.Controls.Add(btnAdd);

            btnMarkPaid = NeonTheme.CreateNeonButton("✅ MARK PAID", NeonTheme.NeonCyan);
            btnMarkPaid.Location = new Point(150, 72); btnMarkPaid.Size = new Size(140, 32);
            btnMarkPaid.Click += (s, e) => {
                if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Select a fee record!"); return; }
                int fid = Convert.ToInt32(dgv.SelectedRows[0].Cells[0].Value);
                DatabaseHelper.ExecuteNonQuery("UPDATE Fee SET Status='Paid' WHERE FeeID=@id", new[] { new SqlParameter("@id", fid) });
                MessageBox.Show("✅ Marked as Paid!"); LoadData();
            };
            p.Controls.Add(btnMarkPaid);

            dgv = NeonTheme.CreateNeonGrid();
            dgv.Location = new Point(20, 185);
            dgv.Size = new Size(940, 510);
            this.Controls.Add(dgv);
        }

        private void LoadData()
        {
            var students = DatabaseHelper.ExecuteQuery("SELECT StudentID, Name FROM Student");
            cmbStudent.DataSource = students;
            cmbStudent.DisplayMember = "Name";
            cmbStudent.ValueMember = "StudentID";

            dgv.DataSource = DatabaseHelper.ExecuteQuery(
                "SELECT f.FeeID, s.Name AS Student, f.Month, f.Amount, f.Status FROM Fee f JOIN Student s ON f.StudentID=s.StudentID ORDER BY f.FeeID DESC");
        }
    }
}
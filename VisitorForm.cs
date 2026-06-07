using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using HostelAllocationSystem.Database;
using HostelAllocationSystem.Helpers;

namespace HostelAllocationSystem.Forms
{
    public class VisitorForm : Form
    {
        private ComboBox cmbStudent;
        private TextBox txtVisitorName, txtPurpose;
        private Button btnCheckin, btnCheckout;
        private DataGridView dgv;

        public VisitorForm() { InitializeComponent(); LoadData(); }

        private void InitializeComponent()
        {
            NeonTheme.ApplyForm(this);
            this.Size = new Size(980, 720);

            Label lbl = NeonTheme.CreateLabel("👁 VISITOR LOG", NeonTheme.NeonPink, new Font("Segoe UI", 16, FontStyle.Bold));
            lbl.Location = new Point(20, 15);
            this.Controls.Add(lbl);

            Panel p = NeonTheme.CreateCard(20, 55, 940, 130);
            p.Paint += (s, e) => { using (Pen pen = new Pen(NeonTheme.NeonPink, 1)) e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1); };
            this.Controls.Add(p);

            Label l1 = NeonTheme.CreateLabel("Student (Visitee)", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l1.Location = new Point(10, 10); p.Controls.Add(l1);
            cmbStudent = new ComboBox { Location = new Point(10, 28), Size = new Size(200, 28), BackColor = Color.FromArgb(25, 25, 35), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            p.Controls.Add(cmbStudent);

            Label l2 = NeonTheme.CreateLabel("Visitor Name", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l2.Location = new Point(220, 10); p.Controls.Add(l2);
            txtVisitorName = NeonTheme.CreateNeonTextBox();
            txtVisitorName.Location = new Point(220, 28); txtVisitorName.Size = new Size(200, 28); p.Controls.Add(txtVisitorName);

            Label l3 = NeonTheme.CreateLabel("Purpose", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l3.Location = new Point(430, 10); p.Controls.Add(l3);
            txtPurpose = NeonTheme.CreateNeonTextBox();
            txtPurpose.Location = new Point(430, 28); txtPurpose.Size = new Size(300, 28); p.Controls.Add(txtPurpose);

            btnCheckin = NeonTheme.CreateNeonButton("🟢 CHECK IN", NeonTheme.NeonGreen);
            btnCheckin.Location = new Point(10, 75); btnCheckin.Size = new Size(140, 35);
            btnCheckin.Click += (s, e) => {
                if (cmbStudent.SelectedValue == null) return;
                DatabaseHelper.ExecuteNonQuery("INSERT INTO VisitorLog (StudentID,VisitorName,EntryTime,Purpose) VALUES (@s,@v,GETDATE(),@p)",
                    new[] { new SqlParameter("@s", cmbStudent.SelectedValue), new SqlParameter("@v", txtVisitorName.Text), new SqlParameter("@p", txtPurpose.Text) });
                MessageBox.Show("✅ Visitor checked in!"); LoadData();
            };
            p.Controls.Add(btnCheckin);

            btnCheckout = NeonTheme.CreateNeonButton("🔴 CHECK OUT", NeonTheme.NeonPink);
            btnCheckout.Location = new Point(160, 75); btnCheckout.Size = new Size(140, 35);
            btnCheckout.Click += (s, e) => {
                if (dgv.SelectedRows.Count == 0) return;
                int vid = Convert.ToInt32(dgv.SelectedRows[0].Cells[0].Value);
                DatabaseHelper.ExecuteNonQuery("UPDATE VisitorLog SET ExitTime=GETDATE() WHERE VisitorID=@id", new[] { new SqlParameter("@id", vid) });
                MessageBox.Show("✅ Visitor checked out!"); LoadData();
            };
            p.Controls.Add(btnCheckout);

            dgv = NeonTheme.CreateNeonGrid();
            dgv.Location = new Point(20, 195);
            dgv.Size = new Size(940, 500);
            this.Controls.Add(dgv);
        }

        private void LoadData()
        {
            var st = DatabaseHelper.ExecuteQuery("SELECT StudentID, Name FROM Student");
            cmbStudent.DataSource = st; cmbStudent.DisplayMember = "Name"; cmbStudent.ValueMember = "StudentID";
            dgv.DataSource = DatabaseHelper.ExecuteQuery("SELECT v.VisitorID, s.Name AS Student, v.VisitorName, v.Purpose, v.EntryTime, v.ExitTime FROM VisitorLog v JOIN Student s ON v.StudentID=s.StudentID ORDER BY v.VisitorID DESC");
        }
    }
}
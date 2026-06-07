using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using HostelAllocationSystem.Database;
using HostelAllocationSystem.Helpers;

namespace HostelAllocationSystem.Forms
{
    public class AttendanceForm : Form
    {
        private ComboBox cmbStudent, cmbStatus;
        private DateTimePicker dtp;
        private Button btnMark;
        private DataGridView dgv;

        public AttendanceForm() { InitializeComponent(); LoadData(); }

        private void InitializeComponent()
        {
            NeonTheme.ApplyForm(this);
            this.Size = new Size(980, 720);

            Label lbl = NeonTheme.CreateLabel("📅 ATTENDANCE MANAGEMENT", NeonTheme.NeonCyan, new Font("Segoe UI", 16, FontStyle.Bold));
            lbl.Location = new Point(20, 15);
            this.Controls.Add(lbl);

            Panel p = NeonTheme.CreateCard(20, 55, 940, 120);
            p.Paint += (s, e) => { using (Pen pen = new Pen(NeonTheme.NeonCyan, 1)) e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1); };
            this.Controls.Add(p);

            Label l1 = NeonTheme.CreateLabel("Student", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l1.Location = new Point(10, 10); p.Controls.Add(l1);
            cmbStudent = new ComboBox { Location = new Point(10, 28), Size = new Size(220, 28), BackColor = Color.FromArgb(25, 25, 35), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            p.Controls.Add(cmbStudent);

            Label l2 = NeonTheme.CreateLabel("Date", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l2.Location = new Point(240, 10); p.Controls.Add(l2);
            dtp = new DateTimePicker { Location = new Point(240, 28), Size = new Size(160, 28), Format = DateTimePickerFormat.Short };
            p.Controls.Add(dtp);

            Label l3 = NeonTheme.CreateLabel("Status", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l3.Location = new Point(410, 10); p.Controls.Add(l3);
            cmbStatus = new ComboBox { Location = new Point(410, 28), Size = new Size(130, 28), BackColor = Color.FromArgb(25, 25, 35), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            cmbStatus.Items.AddRange(new object[] { "Present", "Absent" });
            cmbStatus.SelectedIndex = 0;
            p.Controls.Add(cmbStatus);

            btnMark = NeonTheme.CreateNeonButton("✅ MARK", NeonTheme.NeonGreen);
            btnMark.Location = new Point(10, 72); btnMark.Size = new Size(130, 32);
            btnMark.Click += (s, e) => {
                if (cmbStudent.SelectedValue == null) return;
                DatabaseHelper.ExecuteNonQuery("INSERT INTO Attendance (StudentID,Date,Status) VALUES (@s,@d,@st)",
                    new[] { new SqlParameter("@s", cmbStudent.SelectedValue), new SqlParameter("@d", dtp.Value.Date), new SqlParameter("@st", cmbStatus.Text) });
                MessageBox.Show("✅ Attendance marked!"); LoadData();
            };
            p.Controls.Add(btnMark);

            dgv = NeonTheme.CreateNeonGrid();
            dgv.Location = new Point(20, 185);
            dgv.Size = new Size(940, 510);
            this.Controls.Add(dgv);
        }

        private void LoadData()
        {
            var st = DatabaseHelper.ExecuteQuery("SELECT StudentID, Name FROM Student");
            cmbStudent.DataSource = st; cmbStudent.DisplayMember = "Name"; cmbStudent.ValueMember = "StudentID";
            dgv.DataSource = DatabaseHelper.ExecuteQuery("SELECT a.AttendanceID, s.Name AS Student, a.Date, a.Status FROM Attendance a JOIN Student s ON a.StudentID=s.StudentID ORDER BY a.Date DESC");
        }
    }
}
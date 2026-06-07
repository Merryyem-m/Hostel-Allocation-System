using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using HostelAllocationSystem.Database;
using HostelAllocationSystem.Helpers;

namespace HostelAllocationSystem.Forms
{
    public class AllocationForm : Form
    {
        private ComboBox cmbStudent, cmbRoom;
        private DateTimePicker dtpStart;
        private Button btnAllocate, btnDeallocate;
        private DataGridView dgv;

        public AllocationForm() { InitializeComponent(); LoadData(); }

        private void InitializeComponent()
        {
            NeonTheme.ApplyForm(this);
            this.Size = new Size(980, 720);

            Label lbl = NeonTheme.CreateLabel("🔑 ROOM ALLOCATION", NeonTheme.NeonCyan, new Font("Segoe UI", 16, FontStyle.Bold));
            lbl.Location = new Point(20, 15);
            this.Controls.Add(lbl);

            Panel p = NeonTheme.CreateCard(20, 55, 940, 120);
            p.Paint += (s, e) => { using (Pen pen = new Pen(NeonTheme.NeonCyan, 1)) e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1); };
            this.Controls.Add(p);

            Label l1 = NeonTheme.CreateLabel("Student", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l1.Location = new Point(10, 10); p.Controls.Add(l1);
            cmbStudent = new ComboBox { Location = new Point(10, 28), Size = new Size(230, 28), BackColor = Color.FromArgb(25, 25, 35), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            p.Controls.Add(cmbStudent);

            Label l2 = NeonTheme.CreateLabel("Available Room", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l2.Location = new Point(250, 10); p.Controls.Add(l2);
            cmbRoom = new ComboBox { Location = new Point(250, 28), Size = new Size(230, 28), BackColor = Color.FromArgb(25, 25, 35), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            p.Controls.Add(cmbRoom);

            Label l3 = NeonTheme.CreateLabel("Start Date", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l3.Location = new Point(490, 10); p.Controls.Add(l3);
            dtpStart = new DateTimePicker { Location = new Point(490, 28), Size = new Size(170, 28), Format = DateTimePickerFormat.Short, CalendarForeColor = Color.White, CalendarMonthBackground = Color.FromArgb(18, 18, 28) };
            p.Controls.Add(dtpStart);

            btnAllocate = NeonTheme.CreateNeonButton("✅ ALLOCATE", NeonTheme.NeonGreen);
            btnAllocate.Location = new Point(10, 72); btnAllocate.Size = new Size(140, 32);
            btnAllocate.Click += BtnAllocate_Click; p.Controls.Add(btnAllocate);

            btnDeallocate = NeonTheme.CreateNeonButton("❌ DEALLOCATE", NeonTheme.NeonPink);
            btnDeallocate.Location = new Point(160, 72); btnDeallocate.Size = new Size(150, 32);
            btnDeallocate.Click += BtnDeallocate_Click; p.Controls.Add(btnDeallocate);

            dgv = NeonTheme.CreateNeonGrid();
            dgv.Location = new Point(20, 185);
            dgv.Size = new Size(940, 510);
            this.Controls.Add(dgv);
        }

        private void LoadData()
        {
            var students = DatabaseHelper.ExecuteQuery("SELECT StudentID, Name + ' (' + RollNo + ')' AS Info FROM Student");
            cmbStudent.DataSource = students;
            cmbStudent.DisplayMember = "Info";
            cmbStudent.ValueMember = "StudentID";

            var rooms = DatabaseHelper.ExecuteQuery("SELECT RoomID, RoomNumber + ' - ' + RoomType + ' (Cap:' + CAST(Capacity AS NVARCHAR) + ')' AS Info FROM Room WHERE OccupiedSeats < Capacity");
            cmbRoom.DataSource = rooms;
            cmbRoom.DisplayMember = "Info";
            cmbRoom.ValueMember = "RoomID";

            dgv.DataSource = DatabaseHelper.ExecuteQuery(
                "SELECT a.AllocationID, s.Name AS Student, s.RollNo, r.RoomNumber, a.StartDate, a.Status FROM Allocation a JOIN Student s ON a.StudentID=s.StudentID JOIN Room r ON a.RoomID=r.RoomID");
        }

        private void BtnAllocate_Click(object sender, EventArgs e)
        {
            if (cmbStudent.SelectedValue == null || cmbRoom.SelectedValue == null) { MessageBox.Show("Select student and room!"); return; }
            int sid = (int)cmbStudent.SelectedValue;
            int rid = (int)cmbRoom.SelectedValue;

            DatabaseHelper.ExecuteNonQuery("INSERT INTO Allocation (StudentID,RoomID,StartDate,Status) VALUES (@s,@r,@d,'Active')",
                new[] { new SqlParameter("@s", sid), new SqlParameter("@r", rid), new SqlParameter("@d", dtpStart.Value.Date) });
            DatabaseHelper.ExecuteNonQuery("UPDATE Room SET OccupiedSeats=OccupiedSeats+1 WHERE RoomID=@id", new[] { new SqlParameter("@id", rid) });
            MessageBox.Show("✅ Student allocated to room!"); LoadData();
        }

        private void BtnDeallocate_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Select an allocation!"); return; }
            int aid = Convert.ToInt32(dgv.SelectedRows[0].Cells["AllocationID"].Value);
            int rid = Convert.ToInt32(dgv.SelectedRows[0].Cells[3].Value);
            DatabaseHelper.ExecuteNonQuery("UPDATE Allocation SET Status='Inactive' WHERE AllocationID=@id", new[] { new SqlParameter("@id", aid) });
            DatabaseHelper.ExecuteNonQuery("UPDATE Room SET OccupiedSeats=OccupiedSeats-1 WHERE RoomID=@id", new[] { new SqlParameter("@id", rid) });
            MessageBox.Show("✅ Deallocated!"); LoadData();
        }
    }
}
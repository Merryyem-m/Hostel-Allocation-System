using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using HostelAllocationSystem.Database;
using HostelAllocationSystem.Helpers;

namespace HostelAllocationSystem.Forms
{
    public class RoomForm : Form
    {
        private TextBox txtRoomNo, txtCapacity;
        private ComboBox cmbType, cmbHostel;
        private Button btnAdd, btnDelete, btnClear;
        private DataGridView dgv;
        private int selectedID = -1;

        public RoomForm() { InitializeComponent(); LoadHostels(); LoadRooms(); }

        private void InitializeComponent()
        {
            NeonTheme.ApplyForm(this);
            this.Size = new Size(980, 720);

            Label lbl = NeonTheme.CreateLabel("🚪 ROOM MANAGEMENT", NeonTheme.NeonGreen, new Font("Segoe UI", 16, FontStyle.Bold));
            lbl.Location = new Point(20, 15);
            this.Controls.Add(lbl);

            Panel p = NeonTheme.CreateCard(20, 55, 940, 120);
            p.Paint += (s, e) => { using (Pen pen = new Pen(NeonTheme.NeonGreen, 1)) e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1); };
            this.Controls.Add(p);

            Label l1 = NeonTheme.CreateLabel("Room Number", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l1.Location = new Point(10, 10); p.Controls.Add(l1);
            txtRoomNo = NeonTheme.CreateNeonTextBox();
            txtRoomNo.Location = new Point(10, 28); txtRoomNo.Size = new Size(150, 28); p.Controls.Add(txtRoomNo);

            Label l2 = NeonTheme.CreateLabel("Room Type", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l2.Location = new Point(170, 10); p.Controls.Add(l2);
            cmbType = new ComboBox();
            cmbType.Items.AddRange(new object[] { "Single", "Double", "Triple" });
            cmbType.Location = new Point(170, 28); cmbType.Size = new Size(130, 28);
            cmbType.BackColor = Color.FromArgb(25, 25, 35); cmbType.ForeColor = Color.White;
            cmbType.FlatStyle = FlatStyle.Flat; p.Controls.Add(cmbType);

            Label l3 = NeonTheme.CreateLabel("Capacity", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l3.Location = new Point(310, 10); p.Controls.Add(l3);
            txtCapacity = NeonTheme.CreateNeonTextBox();
            txtCapacity.Location = new Point(310, 28); txtCapacity.Size = new Size(100, 28); p.Controls.Add(txtCapacity);

            Label l4 = NeonTheme.CreateLabel("Hostel", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l4.Location = new Point(420, 10); p.Controls.Add(l4);
            cmbHostel = new ComboBox();
            cmbHostel.Location = new Point(420, 28); cmbHostel.Size = new Size(200, 28);
            cmbHostel.BackColor = Color.FromArgb(25, 25, 35); cmbHostel.ForeColor = Color.White;
            cmbHostel.FlatStyle = FlatStyle.Flat; p.Controls.Add(cmbHostel);

            btnAdd = NeonTheme.CreateNeonButton("➕ ADD", NeonTheme.NeonGreen);
            btnAdd.Location = new Point(10, 72); btnAdd.Size = new Size(110, 32);
            btnAdd.Click += (s, e) => AddRoom(); p.Controls.Add(btnAdd);

            btnDelete = NeonTheme.CreateNeonButton("🗑 DELETE", NeonTheme.NeonPink);
            btnDelete.Location = new Point(130, 72); btnDelete.Size = new Size(110, 32);
            btnDelete.Click += (s, e) => DeleteRoom(); p.Controls.Add(btnDelete);

            btnClear = NeonTheme.CreateNeonButton("🔄 CLEAR", NeonTheme.NeonPurple);
            btnClear.Location = new Point(250, 72); btnClear.Size = new Size(110, 32);
            btnClear.Click += (s, e) => { txtRoomNo.Text = txtCapacity.Text = ""; cmbType.SelectedIndex = -1; selectedID = -1; };
            p.Controls.Add(btnClear);

            dgv = NeonTheme.CreateNeonGrid();
            dgv.Location = new Point(20, 185);
            dgv.Size = new Size(940, 510);
            dgv.CellClick += (s, e) => {
                if (e.RowIndex < 0) return;
                selectedID = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells[0].Value);
            };
            this.Controls.Add(dgv);
        }

        private void LoadHostels()
        {
            var dt = DatabaseHelper.ExecuteQuery("SELECT HostelID, HostelName FROM Hostel");
            cmbHostel.DataSource = dt;
            cmbHostel.DisplayMember = "HostelName";
            cmbHostel.ValueMember = "HostelID";
        }

        private void LoadRooms() =>
            dgv.DataSource = DatabaseHelper.ExecuteQuery(
                "SELECT r.RoomID, r.RoomNumber, r.RoomType, r.Capacity, r.OccupiedSeats, h.HostelName FROM Room r JOIN Hostel h ON r.HostelID=h.HostelID");

      
        private void AddRoom()
        {
            if (cmbHostel.SelectedValue == null) { MessageBox.Show("Select a hostel!"); return; }

            // ✅ Parse text to int first
            int capacity = 0;
            int.TryParse(txtCapacity.Text, out capacity);

            DatabaseHelper.ExecuteNonQuery(
                "INSERT INTO Room (RoomNumber,RoomType,Capacity,HostelID) VALUES (@rn,@rt,@cap,@hid)",
                new[] {
            new SqlParameter("@rn", txtRoomNo.Text),
            new SqlParameter("@rt", cmbType.Text),
            new SqlParameter("@cap", capacity),        // ✅ int not string
            new SqlParameter("@hid", cmbHostel.SelectedValue)
                });
            MessageBox.Show("✅ Room added!"); LoadRooms();

            }
        
        
        private void DeleteRoom()
        {
            if (selectedID == -1) { MessageBox.Show("Select a room!"); return; }
            if (MessageBox.Show("Delete?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            { DatabaseHelper.ExecuteNonQuery("DELETE FROM Room WHERE RoomID=@id", new[] { new SqlParameter("@id", selectedID) }); LoadRooms(); }
        }
    }
}
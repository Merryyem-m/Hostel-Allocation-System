using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using HostelAllocationSystem.Database;
using HostelAllocationSystem.Helpers;

namespace HostelAllocationSystem.Forms
{
    public class HostelForm : Form
    {
        private TextBox txtName, txtLocation, txtFloors;
        private Button btnAdd, btnUpdate, btnDelete, btnClear;
        private DataGridView dgv;
        private int selectedID = -1;

        public HostelForm() { InitializeComponent(); Load(); }

        private void InitializeComponent()
        {
            NeonTheme.ApplyForm(this);
            this.Size = new Size(980, 720);

            Label lbl = NeonTheme.CreateLabel("🏨 HOSTEL MANAGEMENT", NeonTheme.NeonPink, new Font("Segoe UI", 16, FontStyle.Bold));
            lbl.Location = new Point(20, 15);
            this.Controls.Add(lbl);

            Panel p = NeonTheme.CreateCard(20, 55, 940, 120);
            p.Paint += (s, e) => { using (Pen pen = new Pen(NeonTheme.NeonPink, 1)) e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1); };
            this.Controls.Add(p);

            string[] lbls = { "Hostel Name", "Location", "Total Floors" };
            int x = 10;
            TextBox[] boxes = new TextBox[3];
            for (int i = 0; i < 3; i++)
            {
                Label l = NeonTheme.CreateLabel(lbls[i], NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
                l.Location = new Point(x, 10);
                p.Controls.Add(l);
                boxes[i] = NeonTheme.CreateNeonTextBox();
                boxes[i].Location = new Point(x, 28);
                boxes[i].Size = new Size(200, 28);
                p.Controls.Add(boxes[i]);
                x += 215;
            }
            txtName = boxes[0]; txtLocation = boxes[1]; txtFloors = boxes[2];

            Button[] btns = {
                NeonTheme.CreateNeonButton("➕ ADD", NeonTheme.NeonGreen),
                NeonTheme.CreateNeonButton("✏ UPDATE", NeonTheme.NeonCyan),
                NeonTheme.CreateNeonButton("🗑 DELETE", NeonTheme.NeonPink),
                NeonTheme.CreateNeonButton("🔄 CLEAR", NeonTheme.NeonPurple)
            };
            int bx = 10;
            foreach (var b in btns) { b.Location = new Point(bx, 72); b.Size = new Size(120, 32); p.Controls.Add(b); bx += 130; }
            btns[0].Click += (s, e) => AddRecord();
            btns[1].Click += (s, e) => UpdateRecord();
            btns[2].Click += (s, e) => DeleteRecord();
            btns[3].Click += (s, e) => ClearFields();

            dgv = NeonTheme.CreateNeonGrid();
            dgv.Location = new Point(20, 185);
            dgv.Size = new Size(940, 510);
            dgv.CellClick += (s, e) => {
                if (e.RowIndex < 0) return;
                var row = dgv.Rows[e.RowIndex];
                selectedID = Convert.ToInt32(row.Cells[0].Value);
                txtName.Text = row.Cells[1].Value?.ToString();
                txtLocation.Text = row.Cells[2].Value?.ToString();
                txtFloors.Text = row.Cells[3].Value?.ToString();
            };
            this.Controls.Add(dgv);
        }

        private new void Load() => dgv.DataSource = DatabaseHelper.ExecuteQuery("SELECT HostelID, HostelName, Location, TotalFloors FROM Hostel");

        private void AddRecord()
        {
            DatabaseHelper.ExecuteNonQuery("INSERT INTO Hostel (HostelName,Location,TotalFloors) VALUES (@n,@l,@f)",
                new[] { new SqlParameter("@n", txtName.Text), new SqlParameter("@l", txtLocation.Text), new SqlParameter("@f", txtFloors.Text == "" ? "1" : txtFloors.Text) });
            MessageBox.Show("✅ Hostel added!"); ClearFields(); Load();
        }

        private void UpdateRecord()
        {
            if (selectedID == -1) { MessageBox.Show("Select a hostel!"); return; }
            DatabaseHelper.ExecuteNonQuery("UPDATE Hostel SET HostelName=@n,Location=@l,TotalFloors=@f WHERE HostelID=@id",
                new[] { new SqlParameter("@n", txtName.Text), new SqlParameter("@l", txtLocation.Text), new SqlParameter("@f", txtFloors.Text), new SqlParameter("@id", selectedID) });
            MessageBox.Show("✅ Updated!"); ClearFields(); Load();
        }

        private void DeleteRecord()
        {
            if (selectedID == -1) { MessageBox.Show("Select a hostel!"); return; }
            if (MessageBox.Show("Delete?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            { DatabaseHelper.ExecuteNonQuery("DELETE FROM Hostel WHERE HostelID=@id", new[] { new SqlParameter("@id", selectedID) }); ClearFields(); Load(); }
        }

        private void ClearFields() { txtName.Text = txtLocation.Text = txtFloors.Text = ""; selectedID = -1; }
    }
}
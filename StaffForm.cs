using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using HostelAllocationSystem.Database;
using HostelAllocationSystem.Helpers;

namespace HostelAllocationSystem.Forms
{
    public class StaffForm : Form
    {
        private TextBox txtName, txtRole, txtContact;
        private ComboBox cmbHostel;
        private Button btnAdd, btnDelete;
        private DataGridView dgv;
        private int selectedID = -1;

        public StaffForm() { InitializeComponent(); LoadData(); }

        private void InitializeComponent()
        {
            NeonTheme.ApplyForm(this);
            this.Size = new Size(980, 720);

            Label lbl = NeonTheme.CreateLabel("👥 STAFF & WARDEN MANAGEMENT", NeonTheme.NeonCyan, new Font("Segoe UI", 16, FontStyle.Bold));
            lbl.Location = new Point(20, 15);
            this.Controls.Add(lbl);

            Panel p = NeonTheme.CreateCard(20, 55, 940, 120);
            p.Paint += (s, e) => { using (Pen pen = new Pen(NeonTheme.NeonCyan, 1)) e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1); };
            this.Controls.Add(p);

            string[] lbls = { "Name", "Role", "Contact" };
            int x = 10;
            TextBox[] boxes = new TextBox[3];
            for (int i = 0; i < 3; i++)
            {
                var l = NeonTheme.CreateLabel(lbls[i], NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
                l.Location = new Point(x, 10); p.Controls.Add(l);
                boxes[i] = NeonTheme.CreateNeonTextBox();
                boxes[i].Location = new Point(x, 28); boxes[i].Size = new Size(180, 28);
                p.Controls.Add(boxes[i]); x += 195;
            }
            txtName = boxes[0]; txtRole = boxes[1]; txtContact = boxes[2];

            var lHostel = NeonTheme.CreateLabel("Hostel", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            lHostel.Location = new Point(595, 10); p.Controls.Add(lHostel);
            cmbHostel = new ComboBox { Location = new Point(595, 28), Size = new Size(200, 28), BackColor = Color.FromArgb(25, 25, 35), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            p.Controls.Add(cmbHostel);

            btnAdd = NeonTheme.CreateNeonButton("➕ ADD", NeonTheme.NeonGreen);
            btnAdd.Location = new Point(10, 72); btnAdd.Size = new Size(120, 32);
            btnAdd.Click += (s, e) => {
                DatabaseHelper.ExecuteNonQuery("INSERT INTO Staff (Name,Role,Contact,HostelID) VALUES (@n,@r,@c,@h)",
                    new[] { new SqlParameter("@n", txtName.Text), new SqlParameter("@r", txtRole.Text), new SqlParameter("@c", txtContact.Text), new SqlParameter("@h", cmbHostel.SelectedValue ?? DBNull.Value) });
                MessageBox.Show("✅ Staff added!"); LoadData();
            };
            p.Controls.Add(btnAdd);

            btnDelete = NeonTheme.CreateNeonButton("🗑 DELETE", NeonTheme.NeonPink);
            btnDelete.Location = new Point(140, 72); btnDelete.Size = new Size(120, 32);
            btnDelete.Click += (s, e) => {
                if (selectedID == -1) return;
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Staff WHERE StaffID=@id", new[] { new SqlParameter("@id", selectedID) });
                LoadData();
            };
            p.Controls.Add(btnDelete);

            dgv = NeonTheme.CreateNeonGrid();
            dgv.Location = new Point(20, 185);
            dgv.Size = new Size(940, 510);
            dgv.CellClick += (s, e) => { if (e.RowIndex >= 0) selectedID = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells[0].Value); };
            this.Controls.Add(dgv);
        }

        private void LoadData()
        {
            var h = DatabaseHelper.ExecuteQuery("SELECT HostelID, HostelName FROM Hostel");
            cmbHostel.DataSource = h; cmbHostel.DisplayMember = "HostelName"; cmbHostel.ValueMember = "HostelID";
            dgv.DataSource = DatabaseHelper.ExecuteQuery("SELECT s.StaffID, s.Name, s.Role, s.Contact, h.HostelName FROM Staff s LEFT JOIN Hostel h ON s.HostelID=h.HostelID");
        }
    }
}
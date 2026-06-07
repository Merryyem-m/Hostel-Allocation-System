using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using HostelAllocationSystem.Database;
using HostelAllocationSystem.Helpers;

namespace HostelAllocationSystem.Forms
{
    public class StudentForm : Form
    {
        private TextBox txtName, txtRoll, txtContact, txtDept, txtEmail, txtSearch;
        private Button btnAdd, btnUpdate, btnDelete, btnClear, btnSearch;
        private DataGridView dgvStudents;
        private int selectedID = -1;

        public StudentForm() { InitializeComponent(); LoadStudents(); }

        private void InitializeComponent()
        {
            NeonTheme.ApplyForm(this);
            this.Size = new Size(980, 720);

            // Title
            Label lblTitle = NeonTheme.CreateLabel("🎓 STUDENT MANAGEMENT", NeonTheme.NeonCyan, new Font("Segoe UI", 16, FontStyle.Bold));
            lblTitle.Location = new Point(20, 15);
            this.Controls.Add(lblTitle);

            // Input Panel
            Panel inputPanel = NeonTheme.CreateCard(20, 55, 940, 170);
            inputPanel.Paint += (s, e) => {
                using (Pen pen = new Pen(NeonTheme.NeonPurple, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, inputPanel.Width - 1, inputPanel.Height - 1);
            };
            this.Controls.Add(inputPanel);

            string[] lbls = { "Name", "Roll No", "Contact", "Department", "Email" };
            TextBox[] boxes = { null, null, null, null, null };
            int x = 10, y = 15;

            for (int i = 0; i < lbls.Length; i++)
            {
                Label l = NeonTheme.CreateLabel(lbls[i], NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
                l.Location = new Point(x, y);
                inputPanel.Controls.Add(l);

                boxes[i] = NeonTheme.CreateNeonTextBox();
                boxes[i].Location = new Point(x, y + 18);
                boxes[i].Size = new Size(170, 28);
                inputPanel.Controls.Add(boxes[i]);

                x += 185;
                if (i == 2) { x = 10; y = 85; }
            }

            txtName = boxes[0]; txtRoll = boxes[1]; txtContact = boxes[2];
            txtDept = boxes[3]; txtEmail = boxes[4];

            // Buttons
            btnAdd = NeonTheme.CreateNeonButton("➕ ADD", NeonTheme.NeonGreen);
            btnAdd.Location = new Point(10, 130);
            btnAdd.Size = new Size(120, 32);
            btnAdd.Click += BtnAdd_Click;
            inputPanel.Controls.Add(btnAdd);

            btnUpdate = NeonTheme.CreateNeonButton("✏ UPDATE", NeonTheme.NeonCyan);
            btnUpdate.Location = new Point(140, 130);
            btnUpdate.Size = new Size(120, 32);
            btnUpdate.Click += BtnUpdate_Click;
            inputPanel.Controls.Add(btnUpdate);

            btnDelete = NeonTheme.CreateNeonButton("🗑 DELETE", NeonTheme.NeonPink);
            btnDelete.Location = new Point(270, 130);
            btnDelete.Size = new Size(120, 32);
            btnDelete.Click += BtnDelete_Click;
            inputPanel.Controls.Add(btnDelete);

            btnClear = NeonTheme.CreateNeonButton("🔄 CLEAR", NeonTheme.NeonPurple);
            btnClear.Location = new Point(400, 130);
            btnClear.Size = new Size(120, 32);
            btnClear.Click += (s, e) => ClearFields();
            inputPanel.Controls.Add(btnClear);

            // Search
            txtSearch = NeonTheme.CreateNeonTextBox();
            txtSearch.Location = new Point(560, 130);
            txtSearch.Size = new Size(200, 32);
            inputPanel.Controls.Add(txtSearch);

            btnSearch = NeonTheme.CreateNeonButton("🔍 SEARCH", NeonTheme.NeonCyan);
            btnSearch.Location = new Point(770, 130);
            btnSearch.Size = new Size(130, 32);
            btnSearch.Click += BtnSearch_Click;
            inputPanel.Controls.Add(btnSearch);

            // Grid
            dgvStudents = NeonTheme.CreateNeonGrid();
            dgvStudents.Location = new Point(20, 235);
            dgvStudents.Size = new Size(940, 460);
            dgvStudents.CellClick += DgvStudents_CellClick;
            this.Controls.Add(dgvStudents);
        }

        private void LoadStudents(string filter = "")
        {
            string q = "SELECT StudentID as ID, Name, RollNo as [Roll No], Contact, Department, Email FROM Student";
            if (!string.IsNullOrEmpty(filter))
                q += " WHERE Name LIKE @f OR RollNo LIKE @f";

            SqlParameter[] p = string.IsNullOrEmpty(filter) ? null :
                new[] { new SqlParameter("@f", "%" + filter + "%") };

            dgvStudents.DataSource = DatabaseHelper.ExecuteQuery(q, p);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtRoll.Text))
            { MessageBox.Show("Name and Roll No are required!", "Warning"); return; }

            string q = "INSERT INTO Student (Name, RollNo, Contact, Department, Email) VALUES (@n,@r,@c,@d,@e)";
            SqlParameter[] p = {
                new SqlParameter("@n", txtName.Text),
                new SqlParameter("@r", txtRoll.Text),
                new SqlParameter("@c", txtContact.Text),
                new SqlParameter("@d", txtDept.Text),
                new SqlParameter("@e", txtEmail.Text)
            };
            DatabaseHelper.ExecuteNonQuery(q, p);
            MessageBox.Show("✅ Student added!", "Success");
            ClearFields(); LoadStudents();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedID == -1) { MessageBox.Show("Select a student first!"); return; }

            string q = "UPDATE Student SET Name=@n, RollNo=@r, Contact=@c, Department=@d, Email=@e WHERE StudentID=@id";
            SqlParameter[] p = {
                new SqlParameter("@n", txtName.Text),
                new SqlParameter("@r", txtRoll.Text),
                new SqlParameter("@c", txtContact.Text),
                new SqlParameter("@d", txtDept.Text),
                new SqlParameter("@e", txtEmail.Text),
                new SqlParameter("@id", selectedID)
            };
            DatabaseHelper.ExecuteNonQuery(q, p);
            MessageBox.Show("✅ Updated!", "Success");
            ClearFields(); LoadStudents();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedID == -1) { MessageBox.Show("Select a student first!"); return; }
            if (MessageBox.Show("Delete this student?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Student WHERE StudentID=@id",
                    new[] { new SqlParameter("@id", selectedID) });
                MessageBox.Show("✅ Deleted!", "Success");
                ClearFields(); LoadStudents();
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e) => LoadStudents(txtSearch.Text);

        private void DgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvStudents.Rows[e.RowIndex];
            selectedID = Convert.ToInt32(row.Cells["ID"].Value);
            txtName.Text = row.Cells["Name"].Value.ToString();
            txtRoll.Text = row.Cells["Roll No"].Value.ToString();
            txtContact.Text = row.Cells["Contact"].Value?.ToString();
            txtDept.Text = row.Cells["Department"].Value?.ToString();
            txtEmail.Text = row.Cells["Email"].Value?.ToString();
        }

        private void ClearFields()
        {
            txtName.Text = txtRoll.Text = txtContact.Text = txtDept.Text = txtEmail.Text = "";
            selectedID = -1;
        }
    }
}
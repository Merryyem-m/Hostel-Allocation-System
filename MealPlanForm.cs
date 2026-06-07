using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using HostelAllocationSystem.Database;
using HostelAllocationSystem.Helpers;

namespace HostelAllocationSystem.Forms
{
    public class MealPlanForm : Form
    {
        private ComboBox cmbStudent, cmbPlan;
        private TextBox txtCost;
        private Button btnAssign, btnRemove;
        private DataGridView dgv;
        private int selectedID = -1;

        public MealPlanForm() { InitializeComponent(); LoadData(); }

        private void InitializeComponent()
        {
            NeonTheme.ApplyForm(this);
            this.Size = new Size(980, 720);

            Label lbl = NeonTheme.CreateLabel("🍽 MEAL PLAN MANAGEMENT", NeonTheme.NeonGreen, new Font("Segoe UI", 16, FontStyle.Bold));
            lbl.Location = new Point(20, 15);
            this.Controls.Add(lbl);

            Panel p = NeonTheme.CreateCard(20, 55, 940, 120);
            p.Paint += (s, e) => { using (Pen pen = new Pen(NeonTheme.NeonGreen, 1)) e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1); };
            this.Controls.Add(p);

            Label l1 = NeonTheme.CreateLabel("Student", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l1.Location = new Point(10, 10); p.Controls.Add(l1);
            cmbStudent = new ComboBox { Location = new Point(10, 28), Size = new Size(220, 28), BackColor = Color.FromArgb(25, 25, 35), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            p.Controls.Add(cmbStudent);

            Label l2 = NeonTheme.CreateLabel("Meal Plan", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l2.Location = new Point(240, 10); p.Controls.Add(l2);
            cmbPlan = new ComboBox { Location = new Point(240, 28), Size = new Size(180, 28), BackColor = Color.FromArgb(25, 25, 35), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            cmbPlan.Items.AddRange(new object[] { "Full Board", "Half Board", "Breakfast Only", "No Meals" });
            cmbPlan.SelectedIndex = 0;
            p.Controls.Add(cmbPlan);

            Label l3 = NeonTheme.CreateLabel("Cost (PKR/month)", NeonTheme.SubTextColor, new Font("Segoe UI", 8, FontStyle.Bold));
            l3.Location = new Point(430, 10); p.Controls.Add(l3);
            txtCost = NeonTheme.CreateNeonTextBox();
            txtCost.Location = new Point(430, 28); txtCost.Size = new Size(150, 28); p.Controls.Add(txtCost);

            btnAssign = NeonTheme.CreateNeonButton("✅ ASSIGN", NeonTheme.NeonGreen);
            btnAssign.Location = new Point(10, 72); btnAssign.Size = new Size(130, 32);
            btnAssign.Click += (s, e) => {
                if (cmbStudent.SelectedValue == null) return;
                DatabaseHelper.ExecuteNonQuery("INSERT INTO MealPlan (StudentID,PlanType,Cost) VALUES (@s,@p,@c)",
                    new[] { new SqlParameter("@s", cmbStudent.SelectedValue), new SqlParameter("@p", cmbPlan.Text), new SqlParameter("@c", txtCost.Text) });
                MessageBox.Show("✅ Meal plan assigned!"); LoadData();
            };
            p.Controls.Add(btnAssign);

            btnRemove = NeonTheme.CreateNeonButton("🗑 REMOVE", NeonTheme.NeonPink);
            btnRemove.Location = new Point(150, 72); btnRemove.Size = new Size(130, 32);
            btnRemove.Click += (s, e) => {
                if (selectedID == -1) { MessageBox.Show("Select a record!"); return; }
                DatabaseHelper.ExecuteNonQuery("DELETE FROM MealPlan WHERE MealID=@id", new[] { new SqlParameter("@id", selectedID) });
                MessageBox.Show("✅ Removed!"); LoadData();
            };
            p.Controls.Add(btnRemove);

            dgv = NeonTheme.CreateNeonGrid();
            dgv.Location = new Point(20, 185);
            dgv.Size = new Size(940, 510);
            dgv.CellClick += (s, e) => { if (e.RowIndex >= 0) selectedID = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells[0].Value); };
            this.Controls.Add(dgv);
        }

        private void LoadData()
        {
            var st = DatabaseHelper.ExecuteQuery("SELECT StudentID, Name FROM Student");
            cmbStudent.DataSource = st; cmbStudent.DisplayMember = "Name"; cmbStudent.ValueMember = "StudentID";
            dgv.DataSource = DatabaseHelper.ExecuteQuery("SELECT m.MealID, s.Name AS Student, m.PlanType, m.Cost FROM MealPlan m JOIN Student s ON m.StudentID=s.StudentID");
        }
    }
}
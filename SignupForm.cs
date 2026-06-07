using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using HostelAllocationSystem.Database;
using HostelAllocationSystem.Helpers;

namespace HostelAllocationSystem.Forms
{
    public class SignupForm : Form
    {
        private TextBox txtUsername, txtPassword, txtConfirm;
        private Button btnSignup, btnBack;
        private Label lblError;
        private Panel centerPanel;

        public SignupForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(900, 600);
            this.Text = "Hostel System — Sign Up";
            this.StartPosition = FormStartPosition.CenterScreen;
            NeonTheme.ApplyForm(this);

            this.Paint += (s, e) => {
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    this.ClientRectangle,
                    Color.FromArgb(10, 10, 15),
                    Color.FromArgb(25, 5, 20),
                    System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal))
                    e.Graphics.FillRectangle(brush, this.ClientRectangle);
            };

            centerPanel = new Panel();
            centerPanel.Size = new Size(380, 460);
            centerPanel.Location = new Point((900 - 380) / 2, (600 - 460) / 2);
            centerPanel.BackColor = Color.FromArgb(18, 18, 28);
            this.Controls.Add(centerPanel);

            centerPanel.Paint += (s, e) => {
                using (Pen pen = new Pen(NeonTheme.NeonPink, 2))
                    e.Graphics.DrawRectangle(pen, 0, 0, centerPanel.Width - 1, centerPanel.Height - 1);
            };

            Label lblTitle = new Label();
            lblTitle.Text = "✨ CREATE ACCOUNT";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = NeonTheme.NeonPink;
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(380, 40);
            lblTitle.Location = new Point(0, 30);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.BackColor = Color.Transparent;
            centerPanel.Controls.Add(lblTitle);

            int y = 100;
            string[] labels = { "USERNAME", "PASSWORD", "CONFIRM PASSWORD" };
            TextBox[] boxes = new TextBox[3];

            for (int i = 0; i < 3; i++)
            {
                Label lbl = NeonTheme.CreateLabel(labels[i], NeonTheme.NeonPurple, new Font("Segoe UI", 8, FontStyle.Bold));
                lbl.Location = new Point(50, y);
                centerPanel.Controls.Add(lbl);

                boxes[i] = NeonTheme.CreateNeonTextBox();
                boxes[i].Location = new Point(50, y + 20);
                boxes[i].Size = new Size(280, 35);
                if (i > 0) boxes[i].PasswordChar = '●';
                centerPanel.Controls.Add(boxes[i]);
                y += 80;
            }

            txtUsername = boxes[0];
            txtPassword = boxes[1];
            txtConfirm = boxes[2];

            lblError = NeonTheme.CreateLabel("", NeonTheme.NeonPink);
            lblError.Location = new Point(50, y);
            lblError.Size = new Size(280, 20);
            lblError.AutoSize = false;
            centerPanel.Controls.Add(lblError);

            btnSignup = NeonTheme.CreateNeonButton("SIGN UP", NeonTheme.NeonPink);
            btnSignup.Location = new Point(50, y + 25);
            btnSignup.Size = new Size(280, 45);
            btnSignup.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnSignup.Click += BtnSignup_Click;
            centerPanel.Controls.Add(btnSignup);

            btnBack = new Button();
            btnBack.Text = "← Back to Login";
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.ForeColor = NeonTheme.NeonCyan;
            btnBack.BackColor = Color.Transparent;
            btnBack.Font = new Font("Segoe UI", 9, FontStyle.Underline);
            btnBack.Location = new Point(100, y + 80);
            btnBack.Size = new Size(180, 30);
            btnBack.Cursor = Cursors.Hand;
            btnBack.Click += (s, e) => { new LoginForm().Show(); this.Close(); };
            centerPanel.Controls.Add(btnBack);
        }

        private void BtnSignup_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
            { lblError.Text = "⚠ Fill all fields"; return; }

            if (txtPassword.Text != txtConfirm.Text)
            { lblError.Text = "✖ Passwords don't match"; return; }

            string query = "INSERT INTO Users (Username, Password, Role) VALUES (@u, @p, 'Admin')";
            SqlParameter[] pars = {
                new SqlParameter("@u", txtUsername.Text.Trim()),
                new SqlParameter("@p", txtPassword.Text.Trim())
            };

            try
            {
                DatabaseHelper.ExecuteNonQuery(query, pars);
                MessageBox.Show("✅ Account created! Please login.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                new LoginForm().Show();
                this.Close();
            }
            catch
            {
                lblError.Text = "✖ Username already exists";
            }
        }
    }
}
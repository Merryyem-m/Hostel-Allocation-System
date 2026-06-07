using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using HostelAllocationSystem.Database;
using HostelAllocationSystem.Helpers;

namespace HostelAllocationSystem.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUsername, txtPassword;
        private Button btnLogin, btnGoSignup;
        private Label lblError, lblCat;
        private Timer animTimer;
        private int catX = 20;
        private bool movRight = true;
        private int frame = 0;
        private string[] catFrames = { "=^.^=", "=^-^=", "=^.^=", "=^OwO" };

        public LoginForm()
        {
            InitializeComponent();
            StartCat();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(960, 620);
            this.Text = "Hostel Allocation System — Login";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Soft purple gradient background
            this.Paint += (s, e) =>
            {
                using (LinearGradientBrush b = new LinearGradientBrush(
                    this.ClientRectangle,
                    Color.FromArgb(235, 220, 255),
                    Color.FromArgb(255, 225, 245),
                    LinearGradientMode.ForwardDiagonal))
                    e.Graphics.FillRectangle(b, this.ClientRectangle);
            };

            // ── LEFT PANEL ──
            Panel leftPanel = new Panel();
            leftPanel.Size = new Size(400, 620);
            leftPanel.Location = new Point(0, 0);
            leftPanel.BackColor = Color.Transparent;
            this.Controls.Add(leftPanel);

            leftPanel.Paint += (s, e) =>
            {
                using (LinearGradientBrush b = new LinearGradientBrush(
                    leftPanel.ClientRectangle,
                    Color.FromArgb(200, 90, 30, 140),
                    Color.FromArgb(200, 210, 140, 200),
                    LinearGradientMode.ForwardDiagonal))
                    e.Graphics.FillRectangle(b, leftPanel.ClientRectangle);
            };

            // House icon
            Label lblIcon = new Label();
            lblIcon.Text = "🏠";
            lblIcon.Font = new Font("Segoe UI", 65);
            lblIcon.ForeColor = Color.White;
            lblIcon.Location = new Point(130, 70);
            lblIcon.AutoSize = true;
            lblIcon.BackColor = Color.Transparent;
            leftPanel.Controls.Add(lblIcon);

            // App name
            Label lblAppName = new Label();
            lblAppName.Text = "Hostel\nAllocation\nSystem";
            lblAppName.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            lblAppName.ForeColor = Color.White;
            lblAppName.Location = new Point(60, 200);
            lblAppName.AutoSize = true;
            lblAppName.BackColor = Color.Transparent;
            leftPanel.Controls.Add(lblAppName);

            // Tagline
            Label lblTag = new Label();
            lblTag.Text = "Smart • Simple • Secure";
            lblTag.Font = new Font("Segoe UI", 10, FontStyle.Italic);
            lblTag.ForeColor = Color.FromArgb(230, 255, 255, 255);
            lblTag.Location = new Point(60, 380);
            lblTag.AutoSize = true;
            lblTag.BackColor = Color.Transparent;
            leftPanel.Controls.Add(lblTag);

            // Animated cat
            lblCat = new Label();
            lblCat.Text = "=^.^=  ♡";
            lblCat.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lblCat.ForeColor = Color.White;
            lblCat.AutoSize = true;
            lblCat.BackColor = Color.Transparent;
            lblCat.Location = new Point(20, 490);
            leftPanel.Controls.Add(lblCat);

            // Paw label
            Label lblPaw = new Label();
            lblPaw.Text = "🐾  Welcome!  🐾";
            lblPaw.Font = new Font("Segoe UI", 9);
            lblPaw.ForeColor = Color.FromArgb(200, 255, 255, 255);
            lblPaw.AutoSize = true;
            lblPaw.BackColor = Color.Transparent;
            lblPaw.Location = new Point(95, 548);
            leftPanel.Controls.Add(lblPaw);

            // ── RIGHT: LOGIN CARD ──
            Panel card = new Panel();
            card.Size = new Size(420, 490);
            card.Location = new Point(450, (620 - 490) / 2);
            card.BackColor = Color.White;
            this.Controls.Add(card);

            card.Paint += (s, e) =>
            {
                // purple gradient top bar
                using (LinearGradientBrush b = new LinearGradientBrush(
                    new Rectangle(0, 0, card.Width, 8),
                    NeonTheme.AccentDark,
                    NeonTheme.AccentBlush,
                    LinearGradientMode.Horizontal))
                    e.Graphics.FillRectangle(b, 0, 0, card.Width, 8);
                // soft border
                using (Pen p = new Pen(Color.FromArgb(220, 200, 240), 1))
                    e.Graphics.DrawRectangle(p, 0, 0, card.Width - 1, card.Height - 1);
            };

            // Welcome text
            Label lblTitle = new Label();
            lblTitle.Text = "Welcome Back! 💜";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = NeonTheme.NeonPurple;
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(420, 40);
            lblTitle.Location = new Point(0, 28);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.BackColor = Color.Transparent;
            card.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Sign in to continue";
            lblSub.Font = new Font("Segoe UI", 9);
            lblSub.ForeColor = NeonTheme.SubTextColor;
            lblSub.AutoSize = false;
            lblSub.Size = new Size(420, 22);
            lblSub.Location = new Point(0, 68);
            lblSub.TextAlign = ContentAlignment.MiddleCenter;
            lblSub.BackColor = Color.Transparent;
            card.Controls.Add(lblSub);

            // Username
            Label lU = NeonTheme.CreateLabel("USERNAME", NeonTheme.AccentMid, new Font("Segoe UI", 8, FontStyle.Bold));
            lU.Location = new Point(50, 115);
            card.Controls.Add(lU);

            txtUsername = NeonTheme.CreateNeonTextBox();
            txtUsername.Location = new Point(50, 133);
            txtUsername.Size = new Size(320, 35);
            txtUsername.Font = new Font("Segoe UI", 11);
            card.Controls.Add(txtUsername);

            // Password
            Label lP = NeonTheme.CreateLabel("PASSWORD", NeonTheme.AccentMid, new Font("Segoe UI", 8, FontStyle.Bold));
            lP.Location = new Point(50, 185);
            card.Controls.Add(lP);

            txtPassword = NeonTheme.CreateNeonTextBox();
            txtPassword.Location = new Point(50, 203);
            txtPassword.Size = new Size(320, 35);
            txtPassword.Font = new Font("Segoe UI", 11);
            txtPassword.PasswordChar = '●';
            card.Controls.Add(txtPassword);

            // Error
            lblError = new Label();
            lblError.Text = "";
            lblError.ForeColor = NeonTheme.NeonPink;
            lblError.Font = new Font("Segoe UI", 9);
            lblError.Location = new Point(50, 248);
            lblError.Size = new Size(320, 20);
            lblError.AutoSize = false;
            lblError.BackColor = Color.Transparent;
            card.Controls.Add(lblError);

            // Login button
            btnLogin = new Button();
            btnLogin.Text = "LOGIN  →";
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.BackColor = NeonTheme.NeonPurple;
            btnLogin.ForeColor = Color.White;
            btnLogin.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnLogin.Location = new Point(50, 278);
            btnLogin.Size = new Size(320, 48);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.MouseOverBackColor = NeonTheme.AccentMid;
            btnLogin.Click += BtnLogin_Click;
            card.Controls.Add(btnLogin);

            // Divider
            Panel div = new Panel();
            div.Size = new Size(320, 1);
            div.Location = new Point(50, 340);
            div.BackColor = Color.FromArgb(220, 200, 240);
            card.Controls.Add(div);

            // Signup link
            btnGoSignup = new Button();
            btnGoSignup.Text = "Don't have an account? Sign Up ✨";
            btnGoSignup.FlatStyle = FlatStyle.Flat;
            btnGoSignup.FlatAppearance.BorderSize = 0;
            btnGoSignup.ForeColor = NeonTheme.AccentMid;
            btnGoSignup.BackColor = Color.Transparent;
            btnGoSignup.Font = new Font("Segoe UI", 9, FontStyle.Underline);
            btnGoSignup.Location = new Point(80, 352);
            btnGoSignup.Size = new Size(260, 28);
            btnGoSignup.Cursor = Cursors.Hand;
            btnGoSignup.Click += (s, e) => { new SignupForm().Show(); this.Hide(); };
            card.Controls.Add(btnGoSignup);

            // Lock note
            Label lblLock = new Label();
            lblLock.Text = "🔒  Secure Login  |  Admin Access Only";
            lblLock.Font = new Font("Segoe UI", 8);
            lblLock.ForeColor = NeonTheme.SubTextColor;
            lblLock.Location = new Point(105, 400);
            lblLock.AutoSize = true;
            lblLock.BackColor = Color.Transparent;
            card.Controls.Add(lblLock);

            this.AcceptButton = btnLogin;
        }

        private void StartCat()
        {
            animTimer = new Timer();
            animTimer.Interval = 200;
            animTimer.Tick += (s, e) =>
            {
                frame = (frame + 1) % catFrames.Length;
                if (movRight)
                {
                    catX += 8;
                    if (catX > 280) movRight = false;
                    lblCat.Text = catFrames[frame] + "  ~";
                }
                else
                {
                    catX -= 8;
                    if (catX < 10) movRight = true;
                    lblCat.Text = "~  " + catFrames[frame];
                }
                lblCat.Location = new Point(catX, 490);
            };
            animTimer.Start();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                lblError.Text = "⚠  Please fill in all fields";
                return;
            }

            DataTable dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Users WHERE Username=@u AND Password=@p",
                new[] { new SqlParameter("@u", user), new SqlParameter("@p", pass) });

            if (dt.Rows.Count > 0)
            {
                animTimer.Stop();
                new DashboardForm(user).Show();
                this.Hide();
            }
            else
            {
                lblError.Text = "✖  Invalid username or password";
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            animTimer?.Stop();
            animTimer?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
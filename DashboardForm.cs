using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using HostelAllocationSystem.Database;
using HostelAllocationSystem.Helpers;

namespace HostelAllocationSystem.Forms
{
    public class DashboardForm : Form
    {
        private string currentUser;
        private Panel sidePanel, contentPanel;
        private Button lastClickedBtn = null;

        public DashboardForm(string username)
        {
            currentUser = username;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(1200, 720);
            this.Text = "Hostel Allocation System";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = NeonTheme.BgColor;

            // ── SIDEBAR ──
            sidePanel = new Panel();
            sidePanel.Size = new Size(220, 720);
            sidePanel.Location = new Point(0, 0);
            sidePanel.BackColor = NeonTheme.SidebarBg;
            this.Controls.Add(sidePanel);

            // Sidebar title bar with gradient
            Panel titleBar = new Panel();
            titleBar.Size = new Size(220, 70);
            titleBar.Location = new Point(0, 0);
            titleBar.BackColor = Color.Transparent;
            sidePanel.Controls.Add(titleBar);

            titleBar.Paint += (s, e) =>
            {
                using (LinearGradientBrush b = new LinearGradientBrush(
                    titleBar.ClientRectangle,
                    NeonTheme.AccentDark,
                    NeonTheme.AccentBlush,
                    LinearGradientMode.Horizontal))
                using (Font f = new Font("Segoe UI", 12, FontStyle.Bold))
                    e.Graphics.DrawString("🏠  HOSTEL SYSTEM", f, b, new PointF(10, 22));
            };

            // User badge
            Panel userBadge = new Panel();
            userBadge.Size = new Size(200, 34);
            userBadge.Location = new Point(10, 78);
            userBadge.BackColor = Color.FromArgb(40, 255, 255, 255);
            sidePanel.Controls.Add(userBadge);

            Label lblU = new Label();
            lblU.Text = "👤  " + currentUser;
            lblU.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblU.ForeColor = NeonTheme.NeonYellow;
            lblU.Location = new Point(8, 7);
            lblU.AutoSize = true;
            userBadge.Controls.Add(lblU);

            // Divider
            Panel div = new Panel();
            div.Size = new Size(200, 1);
            div.Location = new Point(10, 120);
            div.BackColor = Color.FromArgb(80, 255, 255, 255);
            sidePanel.Controls.Add(div);

            // Nav modules
            var modules = new (string text, Color color)[]
            {
                ("📊  Dashboard",     NeonTheme.AccentLight),
                ("🎓  Students",      NeonTheme.AccentLight),
                ("🏨  Hostels",       NeonTheme.AccentLight),
                ("🚪  Rooms",         NeonTheme.AccentLight),
                ("🔑  Allocations",   NeonTheme.AccentLight),
                ("💰  Fees",          NeonTheme.AccentLight),
                ("📢  Complaints",    NeonTheme.AccentLight),
                ("🔧  Maintenance",   NeonTheme.AccentLight),
                ("👥  Staff",         NeonTheme.AccentLight),
                ("👁  Visitors",      NeonTheme.AccentLight),
                ("📅  Attendance",    NeonTheme.AccentLight),
                ("🍽  Meal Plans",    NeonTheme.AccentLight),
            };

            int navY = 130;
            foreach (var (text, color) in modules)
            {
                Button btn = new Button();
                btn.Text = text;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 210, 140, 200);
                btn.BackColor = Color.Transparent;
                btn.ForeColor = Color.FromArgb(210, 200, 230);
                btn.Font = new Font("Segoe UI", 10);
                btn.Size = new Size(220, 42);
                btn.Location = new Point(0, navY);
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.Padding = new Padding(18, 0, 0, 0);
                btn.Cursor = Cursors.Hand;

                string capturedText = text;
                btn.Click += (s, e) =>
                {
                    if (lastClickedBtn != null)
                    {
                        lastClickedBtn.BackColor = Color.Transparent;
                        lastClickedBtn.ForeColor = Color.FromArgb(210, 200, 230);
                    }
                    btn.BackColor = Color.FromArgb(80, 140, 80, 180);
                    btn.ForeColor = NeonTheme.NeonYellow;
                    lastClickedBtn = btn;
                    NavClick(capturedText);
                };

                sidePanel.Controls.Add(btn);
                navY += 43;
            }

            // Logout
            Button btnOut = new Button();
            btnOut.Text = "🚪  LOGOUT";
            btnOut.FlatStyle = FlatStyle.Flat;
            btnOut.FlatAppearance.BorderSize = 0;
            btnOut.BackColor = Color.FromArgb(140, 30, 80);
            btnOut.ForeColor = Color.White;
            btnOut.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnOut.Size = new Size(180, 36);
            btnOut.Location = new Point(20, 672);
            btnOut.Cursor = Cursors.Hand;
            btnOut.Click += (s, e) => { new LoginForm().Show(); this.Close(); };
            sidePanel.Controls.Add(btnOut);

            // ── CONTENT PANEL ──
            contentPanel = new Panel();
            contentPanel.Size = new Size(980, 720);
            contentPanel.Location = new Point(220, 0);
            contentPanel.BackColor = NeonTheme.BgColor;
            this.Controls.Add(contentPanel);

            ShowHome();
        }

        private void NavClick(string tag)
        {
            contentPanel.Controls.Clear();
            if (tag.Contains("Dashboard")) ShowHome();
            else if (tag.Contains("Student")) LoadModule(new StudentForm());
            else if (tag.Contains("Hostel")) LoadModule(new HostelForm());
            else if (tag.Contains("Room")) LoadModule(new RoomForm());
            else if (tag.Contains("Allocation")) LoadModule(new AllocationForm());
            else if (tag.Contains("Fee")) LoadModule(new FeeForm());
            else if (tag.Contains("Complaint")) LoadModule(new ComplaintForm());
            else if (tag.Contains("Maintenance")) LoadModule(new MaintenanceForm());
            else if (tag.Contains("Staff")) LoadModule(new StaffForm());
            else if (tag.Contains("Visitor")) LoadModule(new VisitorForm());
            else if (tag.Contains("Attendance")) LoadModule(new AttendanceForm());
            else if (tag.Contains("Meal")) LoadModule(new MealPlanForm());
        }

        private void LoadModule(Form form)
        {
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(form);
            form.Show();
        }

        private void ShowHome()
        {
            contentPanel.Controls.Clear();

            // ── Header bar ──
            Panel header = new Panel();
            header.Size = new Size(980, 75);
            header.Location = new Point(0, 0);
            header.BackColor = Color.White;
            header.Paint += (s, e) =>
            {
                using (LinearGradientBrush b = new LinearGradientBrush(
                    new Rectangle(0, header.Height - 4, header.Width, 4),
                    NeonTheme.AccentDark, NeonTheme.AccentBlush,
                    LinearGradientMode.Horizontal))
                    e.Graphics.FillRectangle(b, 0, header.Height - 4, header.Width, 4);
            };
            contentPanel.Controls.Add(header);

            Label lblWelcome = new Label();
            lblWelcome.Text = "Welcome back, " + currentUser + "! 💜";
            lblWelcome.Font = new Font("Segoe UI", 17, FontStyle.Bold);
            lblWelcome.ForeColor = NeonTheme.NeonPurple;
            lblWelcome.Location = new Point(25, 12);
            lblWelcome.AutoSize = true;
            header.Controls.Add(lblWelcome);

            Label lblDate = new Label();
            lblDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
            lblDate.Font = new Font("Segoe UI", 9);
            lblDate.ForeColor = NeonTheme.SubTextColor;
            lblDate.Location = new Point(25, 46);
            lblDate.AutoSize = true;
            header.Controls.Add(lblDate);

            // ── Overview label ──
            Label lblOv = new Label();
            lblOv.Text = "📊  Overview";
            lblOv.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblOv.ForeColor = NeonTheme.DarkText;
            lblOv.Location = new Point(25, 92);
            lblOv.AutoSize = true;
            contentPanel.Controls.Add(lblOv);

            // ── Stat cards ──
            string[] titles = { "Students", "Rooms", "Active\nAllocations", "Pending\nComplaints" };
            string[] queries = {
                "SELECT COUNT(*) FROM Student",
                "SELECT COUNT(*) FROM Room",
                "SELECT COUNT(*) FROM Allocation WHERE Status='Active'",
                "SELECT COUNT(*) FROM Complaint WHERE Status='Pending'"
            };
            Color[] colors = { NeonTheme.AccentDark, NeonTheme.AccentMid, NeonTheme.AccentLight, NeonTheme.AccentBlush };
            string[] icons = { "🎓", "🚪", "🔑", "📢" };

            int cx = 25;
            for (int i = 0; i < 4; i++)
            {
                object val = DatabaseHelper.ExecuteScalar(queries[i]);
                string count = val?.ToString() ?? "0";

                Panel card = new Panel();
                card.Size = new Size(215, 118);
                card.Location = new Point(cx, 122);
                card.BackColor = Color.White;

                Color c = colors[i];
                string ico = icons[i];
                string title = titles[i];

                card.Paint += (s, e) =>
                {
                    using (LinearGradientBrush b = new LinearGradientBrush(
                        new Rectangle(0, 0, card.Width, 6), c, ControlPaint.Light(c, 0.5f), 0f))
                        e.Graphics.FillRectangle(b, 0, 0, card.Width, 6);
                    using (Pen p = new Pen(Color.FromArgb(220, 200, 240)))
                        e.Graphics.DrawRectangle(p, 0, 0, card.Width - 1, card.Height - 1);
                };

                Label li = new Label();
                li.Text = ico;
                li.Font = new Font("Segoe UI", 22);
                li.Location = new Point(148, 14);
                li.AutoSize = true;
                card.Controls.Add(li);

                Label lc = new Label();
                lc.Text = count;
                lc.Font = new Font("Segoe UI", 28, FontStyle.Bold);
                lc.ForeColor = c;
                lc.Location = new Point(14, 18);
                lc.AutoSize = true;
                card.Controls.Add(lc);

                Label lt = new Label();
                lt.Text = title;
                lt.Font = new Font("Segoe UI", 9);
                lt.ForeColor = NeonTheme.SubTextColor;
                lt.Location = new Point(14, 76);
                lt.AutoSize = true;
                card.Controls.Add(lt);

                contentPanel.Controls.Add(card);
                cx += 228;
            }

            // ── Quick Access ──
            Label lblQ = new Label();
            lblQ.Text = "⚡  Quick Access";
            lblQ.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblQ.ForeColor = NeonTheme.DarkText;
            lblQ.Location = new Point(25, 265);
            lblQ.AutoSize = true;
            contentPanel.Controls.Add(lblQ);

            var quickBtns = new (string label, Color color, string module)[]
            {
                ("➕ Add Student",     NeonTheme.AccentDark,  "Student"),
                ("🔑 Allocate Room",   NeonTheme.AccentMid,   "Allocation"),
                ("💰 Manage Fees",     NeonTheme.AccentLight,  "Fee"),
                ("📢 View Complaints", NeonTheme.AccentBlush, "Complaint"),
            };

            int bx = 25;
            foreach (var (label, color, module) in quickBtns)
            {
                Button qb = new Button();
                qb.Text = label;
                qb.FlatStyle = FlatStyle.Flat;
                qb.FlatAppearance.BorderSize = 0;
                qb.BackColor = color;
                qb.ForeColor = Color.White;
                qb.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                qb.Size = new Size(210, 46);
                qb.Location = new Point(bx, 295);
                qb.Cursor = Cursors.Hand;
                qb.FlatAppearance.MouseOverBackColor = ControlPaint.Light(color, 0.3f);

                string mod = module;
                qb.Click += (s, e) => { contentPanel.Controls.Clear(); NavClick(mod); };

                contentPanel.Controls.Add(qb);
                bx += 222;
            }

            // ── Tips banner ──
            Panel tip = new Panel();
            tip.Size = new Size(930, 55);
            tip.Location = new Point(25, 368);
            tip.BackColor = Color.FromArgb(245, 238, 255);
            tip.Paint += (s, e) =>
            {
                using (Pen p = new Pen(NeonTheme.AccentMid, 2))
                    e.Graphics.DrawRectangle(p, 0, 0, tip.Width - 1, tip.Height - 1);
            };
            contentPanel.Controls.Add(tip);

            Label lblTip = new Label();
            lblTip.Text = "💡  Tip: Allocate a room before managing fees   |   " +
                                "Use the sidebar to switch between modules   |   " +
                                "Check complaints regularly!";
            lblTip.Font = new Font("Segoe UI", 9);
            lblTip.ForeColor = NeonTheme.NeonPurple;
            lblTip.Location = new Point(14, 16);
            lblTip.AutoSize = true;
            tip.Controls.Add(lblTip);
        }
    }
}
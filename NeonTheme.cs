using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace HostelAllocationSystem.Helpers
{
    public static class NeonTheme
    {
        // ══════════════════════════════════════════
        //   PURPLE COLOR SCHEME
        //   Deep Purple / Medium Purple / Soft Lilac / Pink blush
        // ══════════════════════════════════════════
        public static Color BgColor = Color.FromArgb(245, 240, 255);
        public static Color CardColor = Color.White;
        public static Color NeonCyan = Color.FromArgb(130, 60, 180);
        public static Color NeonPink = Color.FromArgb(210, 140, 200);
        public static Color NeonPurple = Color.FromArgb(90, 30, 140);
        public static Color NeonGreen = Color.FromArgb(160, 90, 190);
        public static Color NeonOrange = Color.FromArgb(180, 110, 210);
        public static Color NeonYellow = Color.FromArgb(220, 180, 240);
        public static Color DarkText = Color.FromArgb(40, 15, 60);
        public static Color SubTextColor = Color.FromArgb(120, 80, 150);
        public static Color SidebarBg = Color.FromArgb(50, 15, 80);
        public static Color SidebarText = Color.White;

        public static Color AccentDark = Color.FromArgb(90, 30, 140);
        public static Color AccentMid = Color.FromArgb(140, 80, 180);
        public static Color AccentLight = Color.FromArgb(190, 140, 220);
        public static Color AccentBlush = Color.FromArgb(230, 180, 220);

        public static Font TitleFont = new Font("Segoe UI", 20, FontStyle.Bold);
        public static Font HeadingFont = new Font("Segoe UI", 13, FontStyle.Bold);
        public static Font NormalFont = new Font("Segoe UI", 10, FontStyle.Regular);
        public static Font SmallFont = new Font("Segoe UI", 9, FontStyle.Regular);
        public static Font BoldFont = new Font("Segoe UI", 10, FontStyle.Bold);

        public static void ApplyForm(Form form)
        {
            form.BackColor = BgColor;
            form.ForeColor = DarkText;
            form.Font = NormalFont;
        }

        public static Button CreateNeonButton(string text, Color color)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Size = new Size(160, 40);
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(color, 0.3f);
            return btn;
        }

        public static TextBox CreateNeonTextBox()
        {
            TextBox txt = new TextBox();
            txt.BackColor = Color.FromArgb(250, 245, 255);
            txt.ForeColor = DarkText;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 10);
            txt.Size = new Size(250, 30);
            return txt;
        }

        public static Label CreateLabel(string text, Color color, Font font = null)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.ForeColor = color;
            lbl.Font = font ?? NormalFont;
            lbl.AutoSize = true;
            lbl.BackColor = Color.Transparent;
            return lbl;
        }

        public static DataGridView CreateNeonGrid()
        {
            DataGridView dgv = new DataGridView();
            dgv.BackgroundColor = Color.White;
            dgv.GridColor = Color.FromArgb(210, 190, 230); // solid — no transparency!

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = DarkText;
            dgv.DefaultCellStyle.SelectionBackColor = AccentMid;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgv.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 238, 255);

            dgv.ColumnHeadersDefaultCellStyle.BackColor = AccentDark;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            dgv.ColumnHeadersHeight = 38;
            dgv.EnableHeadersVisualStyles = false;

            dgv.BorderStyle = BorderStyle.None;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowTemplate.Height = 32;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            return dgv;
        }

        public static Panel CreateCard(int x, int y, int width, int height)
        {
            Panel panel = new Panel();
            panel.Location = new Point(x, y);
            panel.Size = new Size(width, height);
            panel.BackColor = Color.White;
            return panel;
        }

        public static Panel CreateInputPanel(int x, int y, int w, int h, Color accent)
        {
            Panel p = new Panel();
            p.Location = new Point(x, y);
            p.Size = new Size(w, h);
            p.BackColor = Color.White;
            p.Paint += (s, e) =>
            {
                using (SolidBrush b = new SolidBrush(accent))
                    e.Graphics.FillRectangle(b, 0, 0, 5, p.Height);
                using (Pen pen = new Pen(Color.FromArgb(220, 200, 240), 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            };
            return p;
        }

        public static ComboBox CreateComboBox()
        {
            ComboBox cmb = new ComboBox();
            cmb.BackColor = Color.FromArgb(250, 245, 255);
            cmb.ForeColor = DarkText;
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.Font = new Font("Segoe UI", 10);
            return cmb;
        }
    }
}
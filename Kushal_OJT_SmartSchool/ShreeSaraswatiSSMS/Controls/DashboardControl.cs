using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ShreeSaraswatiSSMS.Data;
using ShreeSaraswatiSSMS.Helpers;

namespace ShreeSaraswatiSSMS.Controls
{
    public class DashboardControl : UserControl
    {
        private FlowLayoutPanel statCards;
        private Label studentAttendance;
        private Label staffAttendance;
        private Label loggedUsers;
        private Label dailyBills;
        private Label dailyReceipts;
        private Label dailyCancelled;
        private Label academicYear;

        public DashboardControl()
        {
            DoubleBuffered = true;
            BuildUi();
            RefreshDashboard();
        }

        private void BuildUi()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.FromArgb(245, 247, 250);
            Padding = new Padding(18, 16, 18, 18);

            var top = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.Transparent };
            Controls.Add(top);
            var title = new Label
            {
                Text = "Dashboard",
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Color.FromArgb(48, 48, 48),
                AutoSize = true,
                Location = new Point(0, 0)
            };
            top.Controls.Add(title);
            academicYear = new Label
            {
                Text = "Current Academic Year 2083",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(230, 55, 55),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(650, 6)
            };
            top.Controls.Add(academicYear);
            var refresh = new Button { Text = "↻  Refresh", Width = 92, Height = 32, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            UITheme.StyleSecondaryButton(refresh);
            refresh.Location = new Point(Width - 92, 0);
            refresh.Click += (s, e) => RefreshDashboard();
            top.Controls.Add(refresh);
            top.Resize += (s, e) =>
            {
                refresh.Left = top.ClientSize.Width - refresh.Width;
                academicYear.Left = Math.Max(260, top.ClientSize.Width - 310);
            };

            statCards = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 112,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 0, 0, 8)
            };
            Controls.Add(statCards);

            var middle = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 292,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 6, 0, 8)
            };
            middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            Controls.Add(middle);

            var attendanceCard = CardPanel();
            attendanceCard.Dock = DockStyle.Fill;
            attendanceCard.Margin = new Padding(0, 0, 9, 0);
            middle.Controls.Add(attendanceCard, 0, 0);
            attendanceCard.Controls.Add(HeaderLabel("Today's Attendance", 16, 14));
            var stuTitle = new Label { Text = "Student", Font = new Font("Segoe UI", 10F, FontStyle.Bold), AutoSize = true, Location = new Point(135, 57) };
            var staffTitle = new Label { Text = "Staff", Font = new Font("Segoe UI", 10F, FontStyle.Bold), AutoSize = true, Location = new Point(385, 57) };
            attendanceCard.Controls.Add(stuTitle);
            attendanceCard.Controls.Add(staffTitle);
            studentAttendance = AttendanceLabel(attendanceCard, 45, 92);
            staffAttendance = AttendanceLabel(attendanceCard, 295, 92);
            attendanceCard.Controls.Add(studentAttendance);
            attendanceCard.Controls.Add(staffAttendance);
            attendanceCard.Controls.Add(new Label { Text = "Present", Font = UITheme.FontSmall, ForeColor = Color.FromArgb(65, 170, 220), AutoSize = true, Location = new Point(78, 226) });
            attendanceCard.Controls.Add(new Label { Text = "Absent", Font = UITheme.FontSmall, ForeColor = Color.Gray, AutoSize = true, Location = new Point(142, 226) });
            attendanceCard.Controls.Add(new Label { Text = "Present", Font = UITheme.FontSmall, ForeColor = Color.FromArgb(50, 190, 130), AutoSize = true, Location = new Point(328, 226) });
            attendanceCard.Controls.Add(new Label { Text = "Absent", Font = UITheme.FontSmall, ForeColor = Color.Gray, AutoSize = true, Location = new Point(392, 226) });
            attendanceCard.Paint += (s, e) => DrawDonuts(e.Graphics, attendanceCard);

            var usersCard = CardPanel();
            usersCard.Dock = DockStyle.Fill;
            usersCard.Margin = new Padding(9, 0, 0, 0);
            middle.Controls.Add(usersCard, 1, 0);
            usersCard.Controls.Add(HeaderLabel("Logged In Users", 16, 14));
            loggedUsers = new Label { Text = "0 / 0", Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 55, 55), AutoSize = true, Location = new Point(16, 57) };
            usersCard.Controls.Add(loggedUsers);
            AddProgressRow(usersCard, "All Users", 92, Color.FromArgb(45, 91, 210));
            AddProgressRow(usersCard, "Today's Staff", 145, Color.FromArgb(53, 185, 130));
            AddProgressRow(usersCard, "Today's Students/Parents", 198, Color.FromArgb(243, 165, 50));

            var bottom = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 6, 0, 0)
            };
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            Controls.Add(bottom);

            var logCard = CardPanel();
            logCard.Dock = DockStyle.Fill;
            logCard.Margin = new Padding(0, 0, 9, 0);
            bottom.Controls.Add(logCard, 0, 0);
            logCard.Controls.Add(HeaderLabel("Daily Log", 16, 14));
            dailyBills = LogRow(logCard, "Bill Generated", 61, Color.FromArgb(231, 76, 60));
            dailyCancelled = LogRow(logCard, "Bill Cancelled", 103, Color.FromArgb(150, 150, 150));
            dailyReceipts = LogRow(logCard, "Receipt Generated", 145, Color.FromArgb(43, 170, 112));
            logCard.Controls.Add(new Label { Text = "System activity and billing summary", Font = UITheme.FontSmall, ForeColor = Color.Gray, AutoSize = true, Location = new Point(16, 199) });

            var dayBook = CardPanel();
            dayBook.Dock = DockStyle.Fill;
            dayBook.Margin = new Padding(9, 0, 0, 0);
            bottom.Controls.Add(dayBook, 1, 0);
            dayBook.Controls.Add(HeaderLabel("Day Book", 16, 14));
            var chart = new DayBookChart { Dock = DockStyle.Fill, Margin = new Padding(10, 48, 10, 10), BackColor = Color.White };
            dayBook.Controls.Add(chart);
        }

        private Panel CardPanel()
        {
            var p = new Panel { BackColor = Color.White, Padding = new Padding(1) };
            p.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(228, 231, 235));
                e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            };
            return p;
        }

        private Label HeaderLabel(string text, int x, int y) => new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = Color.FromArgb(55, 55, 55),
            AutoSize = true,
            Location = new Point(x, y)
        };

        private Panel MakeStat(string title, string value, string sub, Color bg, string icon)
        {
            var p = new Panel { Width = 260, Height = 96, BackColor = bg, Margin = new Padding(0, 0, 14, 0) };
            p.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(15, 13) });
            p.Controls.Add(new Label { Text = value, Font = new Font("Segoe UI", 25F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(15, 35) });
            p.Controls.Add(new Label { Text = sub, Font = new Font("Segoe UI", 8.5F), ForeColor = Color.White, AutoSize = true, Location = new Point(175, 58) });
            p.Controls.Add(new Label { Text = icon, Font = new Font("Segoe UI Symbol", 30F), ForeColor = Color.FromArgb(70, 255, 255, 255), AutoSize = true, Location = new Point(210, 19) });
            return p;
        }

        private Label AttendanceLabel(Control parent, int x, int y) => new Label
        {
            Text = "Present: 0\nAbsent: 0",
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(75, 75, 75),
            AutoSize = true,
            Location = new Point(x, y),
            TextAlign = ContentAlignment.MiddleCenter
        };

        private void AddProgressRow(Panel parent, string name, int y, Color color)
        {
            parent.Controls.Add(new Label { Text = name, Font = UITheme.FontBodyBold, ForeColor = Color.FromArgb(65, 65, 65), AutoSize = true, Location = new Point(16, y) });
            var bar = new Panel { Height = 9, Left = 16, Top = y + 25, Width = 440, BackColor = Color.FromArgb(230, 234, 239), Anchor = AnchorStyles.Left | AnchorStyles.Right };
            var fill = new Panel { Height = 9, Width = 38, BackColor = color, Dock = DockStyle.Left };
            bar.Controls.Add(fill);
            parent.Controls.Add(bar);
        }

        private Label LogRow(Panel parent, string title, int y, Color color)
        {
            parent.Controls.Add(new Label { Text = title, Font = UITheme.FontBody, ForeColor = color, AutoSize = true, Location = new Point(16, y) });
            var n = new Label { Text = "0", Font = UITheme.FontBodyBold, ForeColor = color, BackColor = Color.FromArgb(250, 230, 230), AutoSize = false, Size = new Size(34, 26), TextAlign = ContentAlignment.MiddleCenter, Location = new Point(240, y - 4), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            parent.Controls.Add(n);
            parent.Resize += (s, e) => n.Left = parent.ClientSize.Width - 52;
            return n;
        }

        private void DrawDonuts(Graphics g, Panel p)
        {
            if (p.Width < 430) return;
            using var gray = new Pen(Color.FromArgb(220, 220, 220), 14);
            using var blue = new Pen(Color.FromArgb(85, 185, 235), 14);
            using var green = new Pen(Color.FromArgb(50, 190, 130), 14);
            var a = new Rectangle(62, 90, 92, 92);
            var b = new Rectangle(312, 90, 92, 92);
            g.DrawArc(gray, a, 0, 360); g.DrawArc(blue, a, -90, 0.1f);
            g.DrawArc(gray, b, 0, 360); g.DrawArc(green, b, -90, 0.1f);
            using var f = new Font("Segoe UI", 8F);
            using var br = new SolidBrush(Color.Gray);
            g.DrawString("100%", f, br, 90, 190); g.DrawString("100%", f, br, 340, 190);
        }

        public void RefreshDashboard()
        {
            try
            {
                statCards.Controls.Clear();
                var students = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM Students WHERE Status='Active';"));
                var male = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM Students WHERE Status='Active' AND Gender='Male';"));
                var female = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM Students WHERE Status='Active' AND Gender='Female';"));
                var staff = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM Teachers WHERE Status='Active';"));
                var staffMale = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM Teachers WHERE Status='Active' AND Gender='Male';"));
                var staffFemale = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM Teachers WHERE Status='Active' AND Gender='Female';"));
                var support = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM Fees WHERE Status IN ('Unpaid','Partial');"));
                var due = Convert.ToDecimal(Db.ExecuteScalar("SELECT COALESCE(SUM(TotalAmount-PaidAmount),0) FROM Fees WHERE TotalAmount>PaidAmount;"));
                var activeUsers = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM Users WHERE IsActive=1;"));

                statCards.Controls.Add(MakeStat("Students", students.ToString(), $"{male} Male   {female} Female", Color.FromArgb(18, 145, 205), "♟"));
                statCards.Controls.Add(MakeStat("Staffs", staff.ToString(), $"{staffMale} Male   {staffFemale} Female", Color.FromArgb(57, 126, 60), "♟"));
                statCards.Controls.Add(MakeStat("Support Logs", support.ToString(), "Pending / Open", Color.FromArgb(226, 52, 67), "●"));
                statCards.Controls.Add(MakeStat("Fee Due", "Rs. " + due.ToString("N0"), $"Active users: {activeUsers}", Color.FromArgb(80, 80, 80), "₹"));

                var present = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM Attendance WHERE AttendanceDate=(SELECT MAX(AttendanceDate) FROM Attendance) AND Status='Present';"));
                var absent = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM Attendance WHERE AttendanceDate=(SELECT MAX(AttendanceDate) FROM Attendance) AND Status='Absent';"));
                studentAttendance.Text = $"Present: {present}\nAbsent: {absent}";
                var staffPresent = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM StaffAttendance WHERE AttendanceDate=(SELECT MAX(AttendanceDate) FROM StaffAttendance) AND Status='Present';"));
                var staffAbsent = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM StaffAttendance WHERE AttendanceDate=(SELECT MAX(AttendanceDate) FROM StaffAttendance) AND Status='Absent';"));
                staffAttendance.Text = $"Present: {staffPresent}\nAbsent: {staffAbsent}";
                loggedUsers.Text = $"0 / {activeUsers}";
                dailyBills.Text = Convert.ToString(Db.ExecuteScalar("SELECT COUNT(*) FROM Fees;"));
                dailyReceipts.Text = Convert.ToString(Db.ExecuteScalar("SELECT COUNT(*) FROM Fees WHERE PaidAmount > 0;"));
                dailyCancelled.Text = "0";
                academicYear.Text = "Current Academic Year 2083";
                Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class DayBookChart : Panel
        {
            public DayBookChart()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var grid = new Pen(Color.FromArgb(225, 228, 232));
                using var axis = new Pen(Color.FromArgb(190, 195, 200));
                int left = 45, top = 25, right = Math.Max(left + 100, Width - 25), bottom = Math.Max(top + 80, Height - 35);
                for (int i = 0; i <= 5; i++)
                {
                    int y = top + (bottom - top) * i / 5;
                    g.DrawLine(grid, left, y, right, y);
                    using var f = new Font("Segoe UI", 7F);
                    using var b = new SolidBrush(Color.Gray);
                    g.DrawString((5 - i).ToString(), f, b, 18, y - 6);
                }
                g.DrawLine(axis, left, bottom, right, bottom);
                g.DrawLine(axis, left, top, left, bottom);
                int bars = 7;
                float step = (right - left) / (float)bars;
                for (int i = 0; i < bars; i++)
                {
                    float value = new[] { 0.25f, 0.55f, 0.4f, 0.7f, 0.5f, 0.8f, 0.6f }[i];
                    float h = (bottom - top - 8) * value;
                    var rect = new RectangleF(left + 18 + i * step, bottom - h, Math.Max(16, step - 24), h);
                    using var brush = new SolidBrush(Color.FromArgb(67, 151, 218));
                    g.FillRectangle(brush, rect);
                    using var f = new Font("Segoe UI", 7F);
                    using var b = new SolidBrush(Color.Gray);
                    g.DrawString("D" + (i + 1), f, b, rect.X + 3, bottom + 6);
                }
            }
        }
    }
}

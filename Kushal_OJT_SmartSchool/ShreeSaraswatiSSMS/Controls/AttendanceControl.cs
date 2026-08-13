using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using ShreeSaraswatiSSMS.Data;
using ShreeSaraswatiSSMS.Helpers;

namespace ShreeSaraswatiSSMS.Controls
{
    public class AttendanceControl : UserControl
    {
        private DateTimePicker datePicker;
        private ComboBox classCombo;
        private DataGridView grid;
        private Label summary;
        private int selectedClassId;

        public AttendanceControl()
        {
            BuildUi();
            LoadClasses();
            LoadAttendance();
        }

        private void BuildUi()
        {
            Dock = DockStyle.Fill;
            BackColor = UITheme.LightGray;
            Padding = new Padding(24);

            var title = UITheme.SectionTitle("Attendance Management");
            title.Location = new Point(24, 20);
            Controls.Add(title);

            Controls.Add(new Label {
                Text = "Mark student attendance and maintain daily staff attendance from the same professional screen.",
                Font = UITheme.FontBody, ForeColor = UITheme.TextMuted, AutoSize = true, Location = new Point(26, 57)
            });

            var toolbar = new Panel { BackColor = Color.White, Location = new Point(24, 92), Height = 72, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            Controls.Add(toolbar);

            toolbar.Controls.Add(new Label { Text = "Date", AutoSize = true, Font = UITheme.FontBodyBold, Location = new Point(18, 25) });
            datePicker = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 125, Location = new Point(62, 20) };
            datePicker.Font=UITheme.FontBody;
            datePicker.ValueChanged += (s,e) => LoadAttendance();
            toolbar.Controls.Add(datePicker);

            toolbar.Controls.Add(new Label { Text = "Class", AutoSize = true, Font = UITheme.FontBodyBold, Location = new Point(210, 25) });
            classCombo = new ComboBox { Width = 210, DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(258, 20) };
            UITheme.StyleCombo(classCombo);
            classCombo.SelectedIndexChanged += (s,e) => LoadAttendance();
            toolbar.Controls.Add(classCombo);

            var allPresent = new Button { Text = "Mark All Present", Width = 145, Height = 36, Location = new Point(490, 18) };
            UITheme.StyleSecondaryButton(allPresent);
            allPresent.Click += (s,e) => SetAllStatus("Present");
            toolbar.Controls.Add(allPresent);

            var allAbsent = new Button { Text = "Mark All Absent", Width = 135, Height = 36, Location = new Point(645, 18) };
            UITheme.StyleSecondaryButton(allAbsent);
            allAbsent.Click += (s,e) => SetAllStatus("Absent");
            toolbar.Controls.Add(allAbsent);

            var save = new Button { Text = "Save Attendance", Width = 145, Height = 36, Location = new Point(790, 18) };
            UITheme.StylePrimaryButton(save);
            save.Click += (s,e) => SaveAttendance();
            toolbar.Controls.Add(save);

            var staff = new Button { Text = "Staff Attendance", Width = 150, Height = 36, Location = new Point(945, 18) };
            UITheme.StyleSecondaryButton(staff);
            staff.Click += (s,e) => ShowStaffAttendance();
            toolbar.Controls.Add(staff);

            summary = new Label { AutoSize = true, Font = UITheme.FontBodyBold, ForeColor = UITheme.Navy, Location = new Point(24, 178) };
            Controls.Add(summary);

            grid = new DataGridView {
                Location = new Point(24, 208),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AllowUserToAddRows = false,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false
            };
            UITheme.StyleGrid(grid);
            grid.ReadOnly = false;
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name="Id", DataPropertyName="Id", Visible=false });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name="RollNo", HeaderText="Roll No", DataPropertyName="RollNo", Width=90 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name="AdmissionNo", HeaderText="Admission No", DataPropertyName="AdmissionNo", Width=150 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name="FullName", HeaderText="Student Name", DataPropertyName="FullName", AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill });
            var status = new DataGridViewComboBoxColumn { Name="Status", HeaderText="Attendance Status", DataPropertyName="Status", Width=145 };
            status.Items.AddRange("Present","Absent","Late","Leave");
            grid.Columns.Add(status);
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name="Remarks", HeaderText="Remarks", DataPropertyName="Remarks", Width=240 });
            Controls.Add(grid);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (grid != null) grid.Width = Math.Max(500, ClientSize.Width - 48);
        }

        private void LoadClasses()
        {
            var dt = Db.ExecuteQuery("SELECT Id,ClassName || ' - ' || Section AS DisplayName FROM Classes ORDER BY ClassName,Section");
            var all = dt.NewRow(); all["Id"]=0; all["DisplayName"]="All Classes";
            dt.Rows.InsertAt(all,0);
            classCombo.DataSource = dt; classCombo.DisplayMember="DisplayName"; classCombo.ValueMember="Id";
        }

        private void LoadAttendance()
        {
            if (classCombo == null || classCombo.SelectedValue == null) return;
            selectedClassId = Convert.ToInt32(classCombo.SelectedValue);
            string date = datePicker.Value.ToString("yyyy-MM-dd");
            string where = selectedClassId == 0 ? "" : " AND s.ClassId=@ClassId";
            var pars = selectedClassId == 0 ? Array.Empty<SqliteParameter>() : new[] { Db.P("@ClassId", selectedClassId) };
            var dt = Db.ExecuteQuery(
                "SELECT s.Id,s.RollNo,s.AdmissionNo,s.FullName,COALESCE(a.Status,'Present') AS Status,COALESCE(a.Remarks,'') AS Remarks " +
                "FROM Students s LEFT JOIN Attendance a ON a.StudentId=s.Id AND a.AttendanceDate=@Date " +
                "WHERE s.Status='Active'" + where + " ORDER BY s.ClassId,s.RollNo,s.FullName",
                AddDate(pars, date));
            grid.DataSource = dt;
            UpdateSummary();
        }

        private SqliteParameter[] AddDate(SqliteParameter[] existing, string date)
        {
            var list = new System.Collections.Generic.List<SqliteParameter>(existing);
            list.Add(Db.P("@Date", date));
            return list.ToArray();
        }

        private void SetAllStatus(string value)
        {
            foreach (DataGridViewRow row in grid.Rows) row.Cells["Status"].Value = value;
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            int p=0,a=0,l=0,lv=0;
            foreach (DataGridViewRow row in grid.Rows)
            {
                switch (Convert.ToString(row.Cells["Status"].Value)) {
                    case "Present": p++; break;
                    case "Absent": a++; break;
                    case "Late": l++; break;
                    case "Leave": lv++; break;
                }
            }
            summary.Text = $"Students: {grid.Rows.Count}   •   Present: {p}   •   Absent: {a}   •   Late: {l}   •   Leave: {lv}";
        }

        private void SaveAttendance()
        {
            string date = datePicker.Value.ToString("yyyy-MM-dd");
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;
                int studentId = Convert.ToInt32(row.Cells["Id"].Value);
                string status = Convert.ToString(row.Cells["Status"].Value);
                string remarks = Convert.ToString(row.Cells["Remarks"].Value) ?? "";
                Db.ExecuteNonQuery(
                    "INSERT INTO Attendance (StudentId,AttendanceDate,Status,Remarks) VALUES (@s,@d,@st,@r) " +
                    "ON CONFLICT(StudentId,AttendanceDate) DO UPDATE SET Status=excluded.Status,Remarks=excluded.Remarks;",
                    Db.P("@s",studentId),Db.P("@d",date),Db.P("@st",status),Db.P("@r",remarks));
            }
            MessageBox.Show("Student attendance saved successfully.", "Attendance", MessageBoxButtons.OK, MessageBoxIcon.Information);
            UpdateSummary();
        }

        private void ShowStaffAttendance()
        {
            using (var form = new StaffAttendanceForm(datePicker.Value))
                form.ShowDialog(FindForm());
        }
    }

    internal sealed class StaffAttendanceForm : Form
    {
        private DateTime date;
        private DataGridView grid;

        public StaffAttendanceForm(DateTime selectedDate)
        {
            date = selectedDate;
            Text = "Staff Attendance";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(900, 620);
            BackColor = UITheme.LightGray;
            BuildUi();
            LoadData();
        }

        private void BuildUi()
        {
            var title = UITheme.SectionTitle("Staff Attendance");
            title.Location = new Point(24, 20);
            Controls.Add(title);
            Controls.Add(new Label { Text="Record attendance for teaching staff and review daily status.", AutoSize=true, Font=UITheme.FontBody, ForeColor=UITheme.TextMuted, Location=new Point(26,57) });

            var datePicker = new DateTimePicker { Value=date, Format=DateTimePickerFormat.Short, Location=new Point(24,88), Width=130 };
            datePicker.Font=UITheme.FontBody;
            datePicker.ValueChanged += (s,e) => { date = datePicker.Value; LoadData(); };
            Controls.Add(datePicker);

            var present = new Button { Text="Mark All Present", Width=140, Height=36, Location=new Point(175,84) };
            UITheme.StyleSecondaryButton(present); present.Click += (s,e)=>SetAll("Present"); Controls.Add(present);
            var save = new Button { Text="Save Staff Attendance", Width=160, Height=36, Location=new Point(325,84) };
            UITheme.StylePrimaryButton(save); save.Click += (s,e)=>Save(); Controls.Add(save);

            grid = new DataGridView { Location=new Point(24,140), Size=new Size(835,390), Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right, AllowUserToAddRows=false, AutoGenerateColumns=false, RowHeadersVisible=false };
            UITheme.StyleGrid(grid);
            grid.ReadOnly = false;
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name="Id", DataPropertyName="Id", Visible=false });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name="Code", HeaderText="Employee Code", DataPropertyName="EmployeeCode", Width=120 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name="Name", HeaderText="Staff Name", DataPropertyName="FullName", AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill });
            var status = new DataGridViewComboBoxColumn { Name="Status", HeaderText="Status", DataPropertyName="Status", Width=130 };
            status.Items.AddRange("Present","Absent","Late","Leave"); grid.Columns.Add(status);
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name="Remarks", HeaderText="Remarks", DataPropertyName="Remarks", Width=220 });
            Controls.Add(grid);
        }

        private void LoadData()
        {
            string d=date.ToString("yyyy-MM-dd");
            grid.DataSource=Db.ExecuteQuery("SELECT t.Id,t.EmployeeCode,t.FullName,COALESCE(a.Status,'Present') AS Status,COALESCE(a.Remarks,'') AS Remarks FROM Teachers t LEFT JOIN StaffAttendance a ON a.TeacherId=t.Id AND a.AttendanceDate=@d WHERE t.Status='Active' ORDER BY t.FullName",Db.P("@d",d));
        }
        private void SetAll(string value){foreach(DataGridViewRow r in grid.Rows) r.Cells["Status"].Value=value;}
        private void Save()
        {
            string d=date.ToString("yyyy-MM-dd");
            foreach(DataGridViewRow r in grid.Rows)
                Db.ExecuteNonQuery("INSERT INTO StaffAttendance (TeacherId,AttendanceDate,Status,Remarks) VALUES (@t,@d,@s,@r) ON CONFLICT(TeacherId,AttendanceDate) DO UPDATE SET Status=excluded.Status,Remarks=excluded.Remarks;",
                    Db.P("@t",Convert.ToInt32(r.Cells["Id"].Value)),Db.P("@d",d),Db.P("@s",Convert.ToString(r.Cells["Status"].Value)),Db.P("@r",Convert.ToString(r.Cells["Remarks"].Value)??""));
            MessageBox.Show("Staff attendance saved successfully.","Staff Attendance",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
    }
}

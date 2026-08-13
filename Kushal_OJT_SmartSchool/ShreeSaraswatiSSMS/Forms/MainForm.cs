using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ShreeSaraswatiSSMS.Controls;
using ShreeSaraswatiSSMS.Helpers;
using ShreeSaraswatiSSMS.Models;

namespace ShreeSaraswatiSSMS.Forms
{
    public class MainForm : Form
    {
        private Panel contentPanel;
        private Label pageTitle;
        private Label userLabel;
        private readonly Dictionary<string, UserControl> pages = new Dictionary<string, UserControl>();
        private Button activeButton;

        public MainForm()
        {
            BuildUi();
            Navigate("Dashboard");
        }

        private void BuildUi()
        {
            Text = "Smart School | Shree Saraswati Secondary School";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1180, 720);
            Size = new Size(1500, 900);
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9.5F);
            DoubleBuffered = true;

            var sidebar = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = Color.FromArgb(43, 75, 145) };
            Controls.Add(sidebar);
            var brand = new Panel { Dock = DockStyle.Top, Height = 166, BackColor = Color.FromArgb(31, 62, 128) };
            sidebar.Controls.Add(brand);
            var logo = new Panel { Size = new Size(92, 92), Location = new Point(64, 12), BackColor = Color.Transparent };
            logo.Paint += (s, e) =>
            {
                var g=e.Graphics; g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using(var outer=new SolidBrush(Color.White)) g.FillEllipse(outer,1,1,90,90);
                using(var ring=new Pen(Color.FromArgb(232,76,69),3)) g.DrawEllipse(ring,3,3,84,84);
                using(var navy=new SolidBrush(Color.FromArgb(31,62,128))) g.FillEllipse(navy,12,12,68,68);
                using(var white=new SolidBrush(Color.White))
                {
                    g.FillRectangle(white,28,40,36,25);
                    g.FillPolygon(white,new[]{new Point(25,40),new Point(46,29),new Point(67,40)});
                    g.FillRectangle(white,31,47,4,15); g.FillRectangle(white,42,47,4,15); g.FillRectangle(white,53,47,4,15);
                }
                using(var f=new Font("Segoe UI",8F,FontStyle.Bold))
                using(var b=new SolidBrush(Color.FromArgb(31,62,128))) g.DrawString("SS",f,b,36,67);
            };
            brand.Controls.Add(logo);
            brand.Controls.Add(new Label { Text = "Shree Saraswati Secondary", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.White, AutoSize = false, Width = 210, Height = 22, TextAlign = ContentAlignment.MiddleCenter, Location = new Point(5, 105) });
            brand.Controls.Add(new Label { Text = "School Management System", Font = new Font("Segoe UI", 8.5F), ForeColor = Color.FromArgb(220, 228, 245), AutoSize = false, Width = 210, Height = 20, TextAlign = ContentAlignment.MiddleCenter, Location = new Point(5, 128) });

            var nav = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(0, 8, 0, 12), BackColor = Color.FromArgb(244, 244, 244) };
            sidebar.Controls.Add(nav);
            AddNav(nav, "◉   Dashboard", "Dashboard");
            AddNav(nav, "⚙   Technical Support", "Technical Support");
            AddNav(nav, "▣   Master Setup                 +", "Master Setup");
            AddNav(nav, "●   Profile Manage              −", "Profile Manage");
            AddNav(nav, "      Staff", "Teachers");
            AddNav(nav, "      Student", "Students");
            AddNav(nav, "      Student Portfolio", "Student Portfolio");
            AddNav(nav, "      Student Information       +", "Students");
            AddNav(nav, "      Student Report", "Reports");
            AddNav(nav, "      Staff Report", "Reports");
            AddNav(nav, "      Smart ID Setup", "Student Portfolio");
            AddNav(nav, "♟   Notice Manage              +", "Notice Manage");
            AddNav(nav, "♟   Attendance & Staff Attendance", "Attendance");
            AddNav(nav, "▣   Assignment", "Assignment");
            AddNav(nav, "▤   Examination                 +", "Exams");
            AddNav(nav, "▦   School Calendar & Events", "School Calendar");
            AddNav(nav, "▤   Routine Manage             +", "Routine Manage");
            AddNav(nav, "▣   Library Manage             +", "Library Manage");
            AddNav(nav, "↔   Proxy Class Setup", "Proxy Class Setup");
            AddNav(nav, "☎   Reception", "Reception");
            AddNav(nav, "▣   Fees & Payments", "Fees");
            AddNav(nav, "▤   Results & Marksheet", "Results");
            AddNav(nav, "🖨   Reports & Printing", "Reports");
            AddNav(nav, "⏻   Log Out", "Logout");

            var header = new Panel { Dock = DockStyle.Top, Height = 76, BackColor = Color.White, Padding = new Padding(18, 0, 18, 0) };
            Controls.Add(header);
            var menu = new Label { Text = "☰", Font = new Font("Segoe UI Symbol", 19F), ForeColor = Color.FromArgb(85, 85, 85), AutoSize = true, Location = new Point(18, 23) };
            header.Controls.Add(menu);
            var phone = new Label { Text = "☎  For Account Training: 9818765022\n   +977-01-5242801, 5910422, 9801065022", Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 55, 55), AutoSize = true, Location = new Point(58, 17) };
            header.Controls.Add(phone);
            var year = new Label { Text = "Current Academic Year  2083", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.Red, AutoSize = true, Anchor = AnchorStyles.Top, Location = new Point(600, 25) };
            header.Controls.Add(year);
            var tools = new Label { Text = "◧   ◎   f   ◉   ♟      ▣        🔔", Font = new Font("Segoe UI Symbol", 11F), ForeColor = Color.FromArgb(35, 120, 180), AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            header.Controls.Add(tools);
            userLabel = new Label { AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 105, 165), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            userLabel.Text = string.IsNullOrWhiteSpace(CurrentUser.FullName) ? CurrentUser.Username : CurrentUser.FullName;
            header.Controls.Add(userLabel);
            var avatar = new Label { Text = "●", Font = new Font("Segoe UI", 30F), ForeColor = Color.FromArgb(215, 215, 215), AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            header.Controls.Add(avatar);
            header.Resize += (s, e) => { tools.Left = header.ClientSize.Width - tools.Width - 300; userLabel.Left = header.ClientSize.Width - userLabel.Width - 58; avatar.Left = header.ClientSize.Width - avatar.Width - 8; year.Left = Math.Max(390, (header.ClientSize.Width - year.Width) / 2); };

            contentPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(245, 247, 250), Padding = new Padding(0) };
            Controls.Add(contentPanel);
            // WinForms docks controls in reverse Z-order.
            // Keep the Fill content behind the Top header and Left sidebar
            // so the sidebar never covers the report/page content.
            Controls.SetChildIndex(contentPanel, 0);
            Controls.SetChildIndex(header, 1);
            Controls.SetChildIndex(sidebar, 2);
        }

        private void AddNav(FlowLayoutPanel parent, string text, string key)
        {
            var button = new Button { Text = text, Tag = key, Width = 218, Height = 35, Margin = new Padding(0, 0, 0, 1), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(244, 244, 244), ForeColor = Color.FromArgb(90, 90, 90), Font = new Font("Segoe UI", 9F), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(14, 0, 0, 0), Cursor = Cursors.Hand };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 235, 239);
            button.Click += (s, e) => { if (key == "Logout") { Logout_Click(s, e); return; } Navigate(key, button); };
            parent.Controls.Add(button);
        }

        private void Navigate(string key, Button clicked = null)
        {
            try
            {
                if (!pages.TryGetValue(key, out var page)) { page = CreatePage(key); pages[key] = page; }
                foreach (Control c in contentPanel.Controls) c.Visible = false;
                page.Dock = DockStyle.Fill; page.Visible = true;
                if (!contentPanel.Controls.Contains(page)) contentPanel.Controls.Add(page);
                page.BringToFront();
                if (activeButton != null) { activeButton.BackColor = Color.FromArgb(244, 244, 244); activeButton.ForeColor = Color.FromArgb(90, 90, 90); }
                if (clicked != null) activeButton = clicked;
                if (activeButton != null) { activeButton.BackColor = Color.FromArgb(232, 76, 69); activeButton.ForeColor = Color.White; }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Navigation Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private UserControl CreatePage(string key)
        {
            switch (key)
            {
                case "Dashboard": return new DashboardControl();
                case "Students": return StudentsPage();
                case "Teachers": return TeachersPage();
                case "Classes": return ClassesPage();
                case "Subjects": return SubjectsPage();
                case "Attendance": return new AttendanceControl();
                case "Fees": return FeesPage();
                case "Exams": return ExamsPage();
                case "Results": return ResultsPage();
                case "Reports": return new ReportsControl();
                case "Technical Support": return InfoPage("Technical Support", "School support desk, account training and system assistance.");
                case "Master Setup": return InfoPage("Master Setup", "Manage classes, sections, subjects, teachers and academic configuration.");
                case "Profile Manage": return StudentsPage();
                case "Student Portfolio": return StudentsPage();
                case "Notice Manage": return InfoPage("Notice Manage", "Create and manage school notices for students, parents and staff.");
                case "Assignment": return InfoPage("Assignment", "Create assignments, set deadlines and track submitted work.");
                case "School Calendar": return new CalendarControl();
                case "Routine Manage": return InfoPage("Routine Manage", "Manage class routines, periods and teacher schedules.");
                case "Library Manage": return InfoPage("Library Manage", "Manage books, issue/return records and library stock.");
                case "Proxy Class Setup": return InfoPage("Proxy Class Setup", "Assign substitute teachers for absent staff.");
                case "Reception": return InfoPage("Reception", "Manage visitors, enquiries, calls and reception records.");
                default: return new DashboardControl();
            }
        }

        private UserControl InfoPage(string title, string description)
        {
            var page = new UserControl { BackColor = Color.FromArgb(245, 247, 250), Padding = new Padding(28) };
            var card = new Panel { Dock = DockStyle.Top, Height = 190, BackColor = Color.White, Padding = new Padding(24) };
            card.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI", 19F, FontStyle.Bold), ForeColor = UITheme.Navy, AutoSize = true, Location = new Point(24, 24) });
            card.Controls.Add(new Label { Text = description, Font = new Font("Segoe UI", 11F), ForeColor = Color.Gray, AutoSize = false, Width = 800, Height = 60, Location = new Point(24, 72) });
            page.Controls.Add(card);
            return page;
        }

        private EntityPage StudentsPage()
        {
            return new EntityPage("Students", "Admissions, guardians, class placement and student status.",
                "SELECT s.Id,s.RollNo,s.AdmissionNo,s.FullName,s.Gender,s.DateOfBirth,s.Phone,c.ClassName || ' - ' || c.Section AS Class,s.Status FROM Students s LEFT JOIN Classes c ON c.Id=s.ClassId",
                "s.FullName", "Id",
                "INSERT INTO Students (RollNo,AdmissionNo,FullName,Gender,DateOfBirth,BirthPlace,Nationality,CitizenshipNo,BloodGroup,Address,Municipality,WardNo,District,Province,Phone,Email,FatherName,FatherPhone,FatherOccupation,MotherName,MotherPhone,MotherOccupation,GuardianName,GuardianPhone,GuardianRelation,EmergencyContact,PreviousSchool,TransportMode,ScholarshipStatus,ClassId,AdmissionDate,Status,Remarks) VALUES (@RollNo,@AdmissionNo,@FullName,@Gender,@DateOfBirth,@BirthPlace,@Nationality,@CitizenshipNo,@BloodGroup,@Address,@Municipality,@WardNo,@District,@Province,@Phone,@Email,@FatherName,@FatherPhone,@FatherOccupation,@MotherName,@MotherPhone,@MotherOccupation,@GuardianName,@GuardianPhone,@GuardianRelation,@EmergencyContact,@PreviousSchool,@TransportMode,@ScholarshipStatus,@ClassId,@AdmissionDate,@Status,@Remarks)",
                "UPDATE Students SET RollNo=@RollNo,AdmissionNo=@AdmissionNo,FullName=@FullName,Gender=@Gender,DateOfBirth=@DateOfBirth,BirthPlace=@BirthPlace,Nationality=@Nationality,CitizenshipNo=@CitizenshipNo,BloodGroup=@BloodGroup,Address=@Address,Municipality=@Municipality,WardNo=@WardNo,District=@District,Province=@Province,Phone=@Phone,Email=@Email,FatherName=@FatherName,FatherPhone=@FatherPhone,FatherOccupation=@FatherOccupation,MotherName=@MotherName,MotherPhone=@MotherPhone,MotherOccupation=@MotherOccupation,GuardianName=@GuardianName,GuardianPhone=@GuardianPhone,GuardianRelation=@GuardianRelation,EmergencyContact=@EmergencyContact,PreviousSchool=@PreviousSchool,TransportMode=@TransportMode,ScholarshipStatus=@ScholarshipStatus,ClassId=@ClassId,AdmissionDate=@AdmissionDate,Status=@Status,Remarks=@Remarks WHERE Id=@Id",
                "DELETE FROM Students WHERE Id=@Id",
                new [] {
                    F("RollNo","Roll No",true), F("AdmissionNo","Admission No",true), F("FullName","Full Name",true), O("Gender","Gender",new[]{"Male","Female","Other"}), F("DateOfBirth","Date of Birth"), F("BirthPlace","Birth Place"), O("Nationality","Nationality",new[]{"Nepali","Indian","Other"}), F("CitizenshipNo","Citizenship No"), O("BloodGroup","Blood Group",new[]{"A+","A-","B+","B-","AB+","AB-","O+","O-"}), F("Address","Address",false,null,null,null,null,true), F("Municipality","Municipality"), F("WardNo","Ward No"), F("District","District"), F("Province","Province"), F("Phone","Student Phone"), F("Email","Student Email"), F("FatherName","Father Name"), F("FatherPhone","Father Phone"), F("FatherOccupation","Father Occupation"), F("MotherName","Mother Name"), F("MotherPhone","Mother Phone"), F("MotherOccupation","Mother Occupation"), F("GuardianName","Guardian Name"), F("GuardianPhone","Guardian Phone"), F("GuardianRelation","Guardian Relation"), F("EmergencyContact","Emergency Contact"), F("PreviousSchool","Previous School"), O("TransportMode","Transport",new[]{"School Bus","Walking","Private Vehicle","Other"}), O("ScholarshipStatus","Scholarship",new[]{"None","Partial","Full"}), L("ClassId","Class",true,"SELECT Id, ClassName || ' - ' || Section AS ClassName FROM Classes ORDER BY ClassName,Section","Id","ClassName"), F("AdmissionDate","Admission Date"), O("Status","Status",new[]{"Active","Inactive","Graduated","Transferred"},true), F("Remarks","Remarks",false,null,null,null,null,true)
                });
        }

        private EntityPage TeachersPage()
        {
            return new EntityPage("Teachers", "Manage teaching staff, qualifications and employment information.",
                "SELECT Id,EmployeeCode,FullName,Gender,Phone,Email,Qualification,Specialization,Salary,Status FROM Teachers",
                "FullName", "Id",
                "INSERT INTO Teachers (EmployeeCode,FullName,Gender,DateOfBirth,Phone,Email,Address,Qualification,Specialization,JoiningDate,Salary,Status) VALUES (@EmployeeCode,@FullName,@Gender,@DateOfBirth,@Phone,@Email,@Address,@Qualification,@Specialization,@JoiningDate,@Salary,@Status)",
                "UPDATE Teachers SET EmployeeCode=@EmployeeCode,FullName=@FullName,Gender=@Gender,DateOfBirth=@DateOfBirth,Phone=@Phone,Email=@Email,Address=@Address,Qualification=@Qualification,Specialization=@Specialization,JoiningDate=@JoiningDate,Salary=@Salary,Status=@Status WHERE Id=@Id",
                "DELETE FROM Teachers WHERE Id=@Id",
                new [] { F("EmployeeCode","Employee Code",true),F("FullName","Full Name",true),O("Gender","Gender",new[]{"Male","Female","Other"}),F("DateOfBirth","Date of Birth"),F("Phone","Phone"),F("Email","Email"),F("Address","Address",false,null,null,null,null,true),F("Qualification","Qualification"),F("Specialization","Specialization"),F("JoiningDate","Joining Date"),F("Salary","Salary",true),O("Status","Status",new[]{"Active","Inactive","On Leave"},true) });
        }

        private EntityPage ClassesPage()
        {
            return new EntityPage("Classes", "Organize sections, capacity and class teachers.",
                "SELECT c.Id,c.ClassName,c.Section,COALESCE(t.FullName,'Not Assigned') AS ClassTeacher,c.Capacity FROM Classes c LEFT JOIN Teachers t ON t.Id=c.ClassTeacherId",
                "c.ClassName", "Id",
                "INSERT INTO Classes (ClassName,Section,ClassTeacherId,Capacity) VALUES (@ClassName,@Section,@ClassTeacherId,@Capacity)",
                "UPDATE Classes SET ClassName=@ClassName,Section=@Section,ClassTeacherId=@ClassTeacherId,Capacity=@Capacity WHERE Id=@Id",
                "DELETE FROM Classes WHERE Id=@Id",
                new [] { F("ClassName","Class Name",true),F("Section","Section",true),L("ClassTeacherId","Class Teacher",false,"SELECT Id,FullName FROM Teachers WHERE Status='Active' ORDER BY FullName","Id","FullName"),F("Capacity","Capacity",true) });
        }

        private EntityPage SubjectsPage()
        {
            return new EntityPage("Subjects", "Configure subjects, teachers and marking schemes.",
                "SELECT s.Id,s.SubjectName,s.SubjectCode,c.ClassName || ' - ' || c.Section AS Class,t.FullName AS Teacher,s.FullMarks,s.PassMarks FROM Subjects s LEFT JOIN Classes c ON c.Id=s.ClassId LEFT JOIN Teachers t ON t.Id=s.TeacherId",
                "s.SubjectName", "Id",
                "INSERT INTO Subjects (SubjectName,SubjectCode,ClassId,TeacherId,FullMarks,PassMarks) VALUES (@SubjectName,@SubjectCode,@ClassId,@TeacherId,@FullMarks,@PassMarks)",
                "UPDATE Subjects SET SubjectName=@SubjectName,SubjectCode=@SubjectCode,ClassId=@ClassId,TeacherId=@TeacherId,FullMarks=@FullMarks,PassMarks=@PassMarks WHERE Id=@Id",
                "DELETE FROM Subjects WHERE Id=@Id",
                new [] { F("SubjectName","Subject Name",true),F("SubjectCode","Subject Code",true),L("ClassId","Class",true,"SELECT Id,ClassName || ' - ' || Section AS ClassName FROM Classes ORDER BY ClassName,Section","Id","ClassName"),L("TeacherId","Teacher",false,"SELECT Id,FullName FROM Teachers WHERE Status='Active' ORDER BY FullName","Id","FullName"),F("FullMarks","Full Marks",true),F("PassMarks","Pass Marks",true) });
        }

        private EntityPage AttendancePage()
        {
            return new EntityPage("Attendance", "Record daily attendance with one entry per student per date.",
                "SELECT a.Id,a.AttendanceDate,s.AdmissionNo,s.FullName,a.Status,a.Remarks FROM Attendance a INNER JOIN Students s ON s.Id=a.StudentId",
                "s.FullName", "Id",
                "INSERT INTO Attendance (StudentId,AttendanceDate,Status,Remarks) VALUES (@StudentId,@AttendanceDate,@Status,@Remarks)",
                "UPDATE Attendance SET StudentId=@StudentId,AttendanceDate=@AttendanceDate,Status=@Status,Remarks=@Remarks WHERE Id=@Id",
                "DELETE FROM Attendance WHERE Id=@Id",
                new [] { L("StudentId","Student",true,"SELECT Id,AdmissionNo || ' - ' || FullName AS StudentName FROM Students WHERE Status='Active' ORDER BY FullName","Id","StudentName"),F("AttendanceDate","Date",true),O("Status","Status",new[]{"Present","Absent","Late","Leave"},true),F("Remarks","Remarks",false,null,null,null,null,true) });
        }

        private EntityPage FeesPage()
        {
            return new EntityPage("Fees & Payments", "Track fee invoices, collections, balances and due dates.",
                "SELECT f.Id,f.FeeType,s.AdmissionNo,s.FullName,f.TotalAmount,f.PaidAmount,(f.TotalAmount-f.PaidAmount) AS Balance,f.DueDate,f.PaidDate,f.Status FROM Fees f INNER JOIN Students s ON s.Id=f.StudentId",
                "s.FullName", "Id",
                "INSERT INTO Fees (StudentId,FeeType,TotalAmount,PaidAmount,DueDate,PaidDate,Status,Remarks) VALUES (@StudentId,@FeeType,@TotalAmount,@PaidAmount,@DueDate,@PaidDate,@Status,@Remarks)",
                "UPDATE Fees SET StudentId=@StudentId,FeeType=@FeeType,TotalAmount=@TotalAmount,PaidAmount=@PaidAmount,DueDate=@DueDate,PaidDate=@PaidDate,Status=@Status,Remarks=@Remarks WHERE Id=@Id",
                "DELETE FROM Fees WHERE Id=@Id",
                new [] { L("StudentId","Student",true,"SELECT Id,AdmissionNo || ' - ' || FullName AS StudentName FROM Students WHERE Status='Active' ORDER BY FullName","Id","StudentName"),F("FeeType","Fee Type",true),F("TotalAmount","Total Amount",true),F("PaidAmount","Paid Amount",true),F("DueDate","Due Date"),F("PaidDate","Paid Date"),O("Status","Status",new[]{"Unpaid","Partial","Paid","Waived"},true),F("Remarks","Remarks",false,null,null,null,null,true) });
        }

        private EntityPage ExamsPage()
        {
            return new EntityPage("Examinations", "Create examination schedules and assign them to classes.",
                "SELECT e.Id,e.ExamName,e.Term,c.ClassName || ' - ' || c.Section AS Class,e.ExamDate,e.Remarks FROM Exams e LEFT JOIN Classes c ON c.Id=e.ClassId",
                "e.ExamName", "Id",
                "INSERT INTO Exams (ExamName,Term,ClassId,ExamDate,Remarks) VALUES (@ExamName,@Term,@ClassId,@ExamDate,@Remarks)",
                "UPDATE Exams SET ExamName=@ExamName,Term=@Term,ClassId=@ClassId,ExamDate=@ExamDate,Remarks=@Remarks WHERE Id=@Id",
                "DELETE FROM Exams WHERE Id=@Id",
                new [] { F("ExamName","Exam Name",true),F("Term","Term"),L("ClassId","Class",true,"SELECT Id,ClassName || ' - ' || Section AS ClassName FROM Classes ORDER BY ClassName,Section","Id","ClassName"),F("ExamDate","Exam Date"),F("Remarks","Remarks",false,null,null,null,null,true) });
        }

        private EntityPage ResultsPage()
        {
            return new EntityPage("Results", "Enter marks for each student, examination and subject.",
                "SELECT r.Id,e.ExamName,s.FullName,sub.SubjectName,r.MarksObtained,sub.FullMarks,sub.PassMarks FROM Results r INNER JOIN Exams e ON e.Id=r.ExamId INNER JOIN Students s ON s.Id=r.StudentId INNER JOIN Subjects sub ON sub.Id=r.SubjectId",
                "s.FullName", "Id",
                "INSERT INTO Results (ExamId,StudentId,SubjectId,MarksObtained) VALUES (@ExamId,@StudentId,@SubjectId,@MarksObtained)",
                "UPDATE Results SET ExamId=@ExamId,StudentId=@StudentId,SubjectId=@SubjectId,MarksObtained=@MarksObtained WHERE Id=@Id",
                "DELETE FROM Results WHERE Id=@Id",
                new [] { L("ExamId","Examination",true,"SELECT Id,ExamName || ' - ' || COALESCE(Term,'') AS ExamName FROM Exams ORDER BY ExamDate DESC","Id","ExamName"),L("StudentId","Student",true,"SELECT Id,AdmissionNo || ' - ' || FullName AS StudentName FROM Students WHERE Status='Active' ORDER BY FullName","Id","StudentName"),L("SubjectId","Subject",true,"SELECT Id,SubjectCode || ' - ' || SubjectName AS SubjectName FROM Subjects ORDER BY SubjectName","Id","SubjectName"),F("MarksObtained","Marks Obtained",true) });
        }

        private static EntityField F(string name,string label,bool required=false,string options=null,string lookupSql=null,string id=null,string text=null,bool multiline=false)
            => new EntityField { Name=name, Label=label, Required=required, Multiline=multiline };
        private static EntityField O(string name,string label,string[] options,bool required=false)
            => new EntityField { Name=name, Label=label, Required=required, Options=options };
        private static EntityField L(string name,string label,bool required,string sql,string id,string text)
            => new EntityField { Name=name, Label=label, Required=required, LookupSql=sql, LookupIdColumn=id, LookupTextColumn=text };

        private void Logout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to log out?", "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            CurrentUser.Clear();
            Close();
        }
    }
}

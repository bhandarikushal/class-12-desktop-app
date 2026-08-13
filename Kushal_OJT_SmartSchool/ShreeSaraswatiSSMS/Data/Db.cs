using System;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;
namespace ShreeSaraswatiSSMS.Data
{
    public static class Db
    {
        public static readonly string DbPath=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"school.db");
        public static string ConnectionString=>$"Data Source={DbPath}";
        public static SqliteConnection GetConnection(){var conn=new SqliteConnection(ConnectionString);conn.Open();using var pragma=conn.CreateCommand();pragma.CommandText="PRAGMA foreign_keys = ON;";pragma.ExecuteNonQuery();return conn;}
        public static void Initialize(){bool isNew=!File.Exists(DbPath);using var conn=GetConnection();using var cmd=conn.CreateCommand();cmd.CommandText=@"
CREATE TABLE IF NOT EXISTS Users (Id INTEGER PRIMARY KEY AUTOINCREMENT, Username TEXT NOT NULL UNIQUE, PasswordHash TEXT NOT NULL, FullName TEXT NOT NULL, Role TEXT NOT NULL, IsActive INTEGER NOT NULL DEFAULT 1);
CREATE TABLE IF NOT EXISTS Teachers (Id INTEGER PRIMARY KEY AUTOINCREMENT, EmployeeCode TEXT NOT NULL UNIQUE, FullName TEXT NOT NULL, Gender TEXT, DateOfBirth TEXT, Phone TEXT, Email TEXT, Address TEXT, Qualification TEXT, Specialization TEXT, JoiningDate TEXT, Salary REAL NOT NULL DEFAULT 0, Status TEXT NOT NULL DEFAULT 'Active');
CREATE TABLE IF NOT EXISTS Classes (Id INTEGER PRIMARY KEY AUTOINCREMENT, ClassName TEXT NOT NULL, Section TEXT NOT NULL, ClassTeacherId INTEGER, Capacity INTEGER NOT NULL DEFAULT 40, FOREIGN KEY (ClassTeacherId) REFERENCES Teachers(Id) ON DELETE SET NULL);
CREATE TABLE IF NOT EXISTS Subjects (Id INTEGER PRIMARY KEY AUTOINCREMENT, SubjectName TEXT NOT NULL, SubjectCode TEXT NOT NULL, ClassId INTEGER, TeacherId INTEGER, FullMarks INTEGER NOT NULL DEFAULT 100, PassMarks INTEGER NOT NULL DEFAULT 35, FOREIGN KEY (ClassId) REFERENCES Classes(Id) ON DELETE CASCADE, FOREIGN KEY (TeacherId) REFERENCES Teachers(Id) ON DELETE SET NULL);
CREATE TABLE IF NOT EXISTS Students (Id INTEGER PRIMARY KEY AUTOINCREMENT, RollNo TEXT NOT NULL, AdmissionNo TEXT NOT NULL UNIQUE, FullName TEXT NOT NULL, Gender TEXT, DateOfBirth TEXT, BirthPlace TEXT, Nationality TEXT, CitizenshipNo TEXT, BloodGroup TEXT, Address TEXT, Municipality TEXT, WardNo TEXT, District TEXT, Province TEXT, Phone TEXT, Email TEXT, FatherName TEXT, FatherPhone TEXT, FatherOccupation TEXT, MotherName TEXT, MotherPhone TEXT, MotherOccupation TEXT, GuardianName TEXT, GuardianPhone TEXT, GuardianRelation TEXT, EmergencyContact TEXT, PreviousSchool TEXT, TransportMode TEXT, ScholarshipStatus TEXT, ClassId INTEGER, AdmissionDate TEXT, Status TEXT NOT NULL DEFAULT 'Active', Remarks TEXT, FOREIGN KEY (ClassId) REFERENCES Classes(Id) ON DELETE SET NULL);
CREATE TABLE IF NOT EXISTS Attendance (Id INTEGER PRIMARY KEY AUTOINCREMENT, StudentId INTEGER NOT NULL, AttendanceDate TEXT NOT NULL, Status TEXT NOT NULL, Remarks TEXT, FOREIGN KEY (StudentId) REFERENCES Students(Id) ON DELETE CASCADE, UNIQUE(StudentId, AttendanceDate));
CREATE TABLE IF NOT EXISTS Fees (Id INTEGER PRIMARY KEY AUTOINCREMENT, StudentId INTEGER NOT NULL, FeeType TEXT NOT NULL, TotalAmount REAL NOT NULL DEFAULT 0, PaidAmount REAL NOT NULL DEFAULT 0, DueDate TEXT, PaidDate TEXT, Status TEXT NOT NULL DEFAULT 'Unpaid', Remarks TEXT, FOREIGN KEY (StudentId) REFERENCES Students(Id) ON DELETE CASCADE);
CREATE TABLE IF NOT EXISTS Exams (Id INTEGER PRIMARY KEY AUTOINCREMENT, ExamName TEXT NOT NULL, Term TEXT, ClassId INTEGER, ExamDate TEXT, Remarks TEXT, FOREIGN KEY (ClassId) REFERENCES Classes(Id) ON DELETE CASCADE);
CREATE TABLE IF NOT EXISTS Results (Id INTEGER PRIMARY KEY AUTOINCREMENT, ExamId INTEGER NOT NULL, StudentId INTEGER NOT NULL, SubjectId INTEGER NOT NULL, MarksObtained REAL NOT NULL DEFAULT 0, FOREIGN KEY (ExamId) REFERENCES Exams(Id) ON DELETE CASCADE, FOREIGN KEY (StudentId) REFERENCES Students(Id) ON DELETE CASCADE, FOREIGN KEY (SubjectId) REFERENCES Subjects(Id) ON DELETE CASCADE, UNIQUE(ExamId, StudentId, SubjectId));
CREATE TABLE IF NOT EXISTS SchoolCalendarEvents (Id INTEGER PRIMARY KEY AUTOINCREMENT, EventDate TEXT NOT NULL, Title TEXT NOT NULL, EventType TEXT NOT NULL DEFAULT 'School Event', Description TEXT, IsHoliday INTEGER NOT NULL DEFAULT 0);
CREATE TABLE IF NOT EXISTS StaffAttendance (Id INTEGER PRIMARY KEY AUTOINCREMENT, TeacherId INTEGER NOT NULL, AttendanceDate TEXT NOT NULL, Status TEXT NOT NULL, Remarks TEXT, FOREIGN KEY (TeacherId) REFERENCES Teachers(Id) ON DELETE CASCADE, UNIQUE(TeacherId, AttendanceDate));";cmd.ExecuteNonQuery();MigrateStudents(conn);if(isNew)SeedData(conn);}
        private static void MigrateStudents(SqliteConnection conn)
        {
            string[] columns = { "BirthPlace","Nationality","CitizenshipNo","BloodGroup","Municipality","WardNo","District","Province","FatherName","FatherPhone","FatherOccupation","MotherName","MotherPhone","MotherOccupation","GuardianName","GuardianPhone","GuardianRelation","EmergencyContact","PreviousSchool","TransportMode","ScholarshipStatus","Remarks" };
            foreach (var column in columns)
            {
                try { using var c=conn.CreateCommand(); c.CommandText=$"ALTER TABLE Students ADD COLUMN {column} TEXT"; c.ExecuteNonQuery(); } catch (SqliteException) { }
            }
        }

        private static void SeedData(SqliteConnection conn)
        {
            using var tx=conn.BeginTransaction();
            void Exec(string sql, params (string name,object val)[] pars){using var c=conn.CreateCommand();c.Transaction=tx;c.CommandText=sql;foreach(var p in pars)c.Parameters.AddWithValue(p.name,p.val??DBNull.Value);c.ExecuteNonQuery();}
            Exec("INSERT INTO Users (Username,PasswordHash,FullName,Role,IsActive) VALUES (@u,@p,@f,@r,1);",("@u","admin"),("@p",HashPassword("admin123")),("@f","System Administrator"),("@r","Administrator"));
            Exec("INSERT INTO Users (Username,PasswordHash,FullName,Role,IsActive) VALUES (@u,@p,@f,@r,1);",("@u","principal"),("@p",HashPassword("principal123")),("@f","Principal - Shree Saraswati Secondary School"),("@r","Administrator"));
            string[,] teachers={{"T-001","Ramesh Prasad Sharma","Male","9841000001","M.Ed. Mathematics","Mathematics"},{"T-002","Sita Kumari Poudel","Female","9841000002","M.Sc. Physics","Science"},{"T-003","Hari Bahadur Thapa","Male","9841000003","M.A. English","English"},{"T-004","Gita Devi Adhikari","Female","9841000004","B.Ed. Social Studies","Social Studies"},{"T-005","Manoj Kumar Bhandari","Male","9841000005","M.Ed. Nepali","Nepali"},{"T-006","Anita Karki","Female","9841000006","B.Sc. Computer Science","Computer"}};
            for(int i=0;i<teachers.GetLength(0);i++) Exec("INSERT INTO Teachers (EmployeeCode,FullName,Gender,DateOfBirth,Phone,Email,Address,Qualification,Specialization,JoiningDate,Salary,Status) VALUES (@c,@n,@g,@d,@ph,@e,@a,@q,@sp,@j,@sal,'Active');",("@c",teachers[i,0]),("@n",teachers[i,1]),("@g",teachers[i,2]),("@d","1982-04-12"),("@ph",teachers[i,3]),("@e",teachers[i,1].Replace(" ",".").ToLower()+"@sssschool.edu.np"),("@a","Satyawati, Gulmi, Lumbini Province"),("@q",teachers[i,4]),("@sp",teachers[i,5]),("@j","2016-06-01"),("@sal",38000+i*2500));
            string[] sections={"A","B"}; int teacherId=1;
            for(int cls=1;cls<=12;cls++) for(int si=0;si<sections.Length;si++){ Exec("INSERT INTO Classes (ClassName,Section,ClassTeacherId,Capacity) VALUES (@cn,@sec,@t,45);",("@cn","Class "+cls),("@sec",sections[si]),("@t",((teacherId-1)%6)+1)); teacherId++; }
            string[,] subjects={{"Nepali","NEP","1"},{"English","ENG","2"},{"Mathematics","MATH","1"},{"Science","SCI","2"},{"Social Studies","SOC","3"},{"Computer Science","COMP","4"}};
            for(int cls=1;cls<=12;cls++){ int classId=(cls-1)*2+1; for(int j=0;j<subjects.GetLength(0);j++) Exec("INSERT INTO Subjects (SubjectName,SubjectCode,ClassId,TeacherId,FullMarks,PassMarks) VALUES (@n,@c,@cl,@t,100,35);",("@n",subjects[j,0]),("@c",subjects[j,1]+cls),("@cl",classId),("@t",(j%6)+1)); }
            string[,] students={
              {"1","ADM-2082-001","Aarav Gurung","Male","2010-03-15","9800000001","Hari Gurung","9800000011","Maya Gurung","9800000012","O+"},
              {"2","ADM-2082-002","Sara Khadka","Female","2010-06-21","9800000002","Rajan Khadka","9800000021","Sita Khadka","9800000022","A+"},
              {"3","ADM-2082-003","Bikash Rana","Male","2010-01-09","9800000003","Prem Rana","9800000031","Ganga Rana","9800000032","B+"},
              {"4","ADM-2082-004","Nisha Oli","Female","2010-09-19","9800000004","Dinesh Oli","9800000041","Kamala Oli","9800000042","A+"},
              {"5","ADM-2082-005","Suman Bhandari","Male","2009-12-10","9800000005","Mohan Bhandari","9800000051","Laxmi Bhandari","9800000052","O+"},
              {"6","ADM-2082-006","Pratima Thapa","Female","2009-07-08","9800000006","Kiran Thapa","9800000061","Sunita Thapa","9800000062","B+"}};
            for(int i=0;i<students.GetLength(0);i++) Exec("INSERT INTO Students (RollNo,AdmissionNo,FullName,Gender,DateOfBirth,BirthPlace,Nationality,CitizenshipNo,BloodGroup,Address,Municipality,WardNo,District,Province,Phone,Email,FatherName,FatherPhone,FatherOccupation,MotherName,MotherPhone,MotherOccupation,GuardianName,GuardianPhone,GuardianRelation,EmergencyContact,PreviousSchool,TransportMode,ScholarshipStatus,ClassId,AdmissionDate,Status,Remarks) VALUES (@r,@adm,@n,@g,@dob,@bp,'Nepali',@cit,@blood,'Satyawati, Gulmi', 'Satyawati Rural Municipality',@ward,'Gulmi','Lumbini Province',@ph,@email,@fn,@fp,'Farmer',@mn,@mp,'Homemaker',@gn,@gp,'Parent',@em,'Local School','School Bus','None',@cl,'2082-01-05','Active','Regular student');",("@r",students[i,0]),("@adm",students[i,1]),("@n",students[i,2]),("@g",students[i,3]),("@dob",students[i,4]),("@bp","Gulmi, Nepal"),("@cit","CIT-2082-"+(100+i).ToString()),("@blood",students[i,10]),("@ward",(i%8+1).ToString()),("@ph",students[i,5]),("@email",students[i,2].Replace(" ",".").ToLower()+"@student.ssschool.edu.np"),("@fn",students[i,6]),("@fp",students[i,7]),("@mn",students[i,8]),("@mp",students[i,9]),("@gn",students[i,6]),("@gp",students[i,7]),("@em",students[i,7]),("@cl",((i%6)/2)*2+1));
            Exec("INSERT INTO Exams (ExamName,Term,ClassId,ExamDate,Remarks) VALUES ('First Terminal Examination','First Term',1,'2082-05-15','Annual academic assessment');");
            Exec("INSERT INTO Exams (ExamName,Term,ClassId,ExamDate,Remarks) VALUES ('Second Terminal Examination','Second Term',1,'2082-09-20','Second terminal assessment');");
            for(int student=1;student<=6;student++){ for(int sub=1;sub<=6;sub++) Exec("INSERT OR IGNORE INTO Results (ExamId,StudentId,SubjectId,MarksObtained) VALUES (1,@s,@sub,@m);",("@s",student),("@sub",sub),("@m",65+((student*sub*3)%30))); }
            for(int student=1;student<=6;student++){ Exec("INSERT INTO Fees (StudentId,FeeType,TotalAmount,PaidAmount,DueDate,PaidDate,Status,Remarks) VALUES (@s,'Monthly Tuition Fee',2500,2000,'2082-06-30','2082-06-25','Partial','Rs. 500 balance');",("@s",student)); Exec("INSERT INTO Fees (StudentId,FeeType,TotalAmount,PaidAmount,DueDate,PaidDate,Status,Remarks) VALUES (@s,'Admission/Annual Fee',3500,3500,'2082-05-30','2082-05-20','Paid','Paid in full');",("@s",student)); }
            for(int student=1;student<=6;student++) for(int d=1;d<=5;d++) Exec("INSERT OR IGNORE INTO Attendance (StudentId,AttendanceDate,Status,Remarks) VALUES (@s,@d,@st,'');",("@s",student),("@d","2082-05-"+d.ToString("00")),("@st",d==3 && student%2==0?"Absent":"Present"));
            // Additional realistic demo records so the dashboard is populated like a live school system.
            string[] extraTeacherNames = {"Kamal Prasad Bista","Mina Gurung","Prakash Adhikari","Rita Sharma","Deepak Thapa","Sabita Poudel","Nabin Karki","Sarita Ghimire","Rajendra Basnet","Bimala Khatri","Dilip Bhandari","Laxmi Rana","Arjun Kunwar","Manju Oli","Tek Bahadur Magar","Pabitra KC","Suresh Gautam","Rekha Bhusal","Milan Shrestha","Anju Acharya","Roshan Pokhrel","Kalpana Neupane","Bishnu Prasad Giri"};
            for (int i = 0; i < extraTeacherNames.Length; i++)
                Exec("INSERT INTO Teachers (EmployeeCode,FullName,Gender,DateOfBirth,Phone,Email,Address,Qualification,Specialization,JoiningDate,Salary,Status) VALUES (@c,@n,@g,@d,@ph,@e,@a,@q,@sp,@j,@sal,'Active');",
                    ("@c", "T-" + (7 + i).ToString("000")), ("@n", extraTeacherNames[i]), ("@g", i % 2 == 0 ? "Male" : "Female"), ("@d", "1980-" + ((i % 9) + 1).ToString("00") + "-15"), ("@ph", "984100" + (10 + i).ToString("0000")), ("@e", "staff" + (7 + i) + "@sssschool.edu.np"), ("@a", "Satyawati, Gulmi, Lumbini Province"), ("@q", i % 2 == 0 ? "M.Ed." : "B.Ed."), ("@sp", subjects[i % subjects.GetLength(0), 0]), ("@j", "2018-" + ((i % 8) + 1).ToString("00") + "-01"), ("@sal", 40000 + i * 1200));

            string[] firstNames = {"Aarav","Aayush","Abhishek","Anish","Anmol","Bibek","Bikash","Bimal","Dipesh","Kushal","Kunjan","Nischal","Prabin","Prakash","Rojan","Roshan","Sagar","Samir","Suman","Sujan","Suraj","Aastha","Anisha","Anu","Asmita","Binita","Kritika","Manisha","Nisha","Pratima","Rachana","Riya","Sabina","Sanjana","Sarina","Sasmita","Sneha","Swastika","Usha","Yuna"};
            string[] lastNames = {"Bhandari","Gurung","Khadka","Rana","Thapa","Ghimire","Adhikari","Sharma","Poudel","Karki","Magar","Oli","Basnet","Bista","Bhusal","Gautam"};
            int existingStudents = 6;
            for (int i = existingStudents; i < 235; i++)
            {
                int n = i + 1;
                string fullName = firstNames[i % firstNames.Length] + " " + lastNames[(i * 3) % lastNames.Length];
                string gender = i % 2 == 0 ? "Male" : "Female";
                string phone = "980" + (1000000 + i).ToString();
                string parentPhone = "981" + (1000000 + i).ToString();
                string admission = "ADM-2083-" + n.ToString("000");
                int classId = (i % 24) + 1;
                Exec("INSERT INTO Students (RollNo,AdmissionNo,FullName,Gender,DateOfBirth,BirthPlace,Nationality,CitizenshipNo,BloodGroup,Address,Municipality,WardNo,District,Province,Phone,Email,FatherName,FatherPhone,FatherOccupation,MotherName,MotherPhone,MotherOccupation,GuardianName,GuardianPhone,GuardianRelation,EmergencyContact,PreviousSchool,TransportMode,ScholarshipStatus,ClassId,AdmissionDate,Status,Remarks) VALUES (@r,@adm,@n,@g,@dob,'Gulmi, Nepal','Nepali',@cit,@blood,'Satyawati, Gulmi','Satyawati Rural Municipality',@ward,'Gulmi','Lumbini Province',@ph,@email,@fn,@fp,'Farmer',@mn,@mp,'Homemaker',@gn,@gp,'Parent',@em,'Local School','School Bus',@sch,@cl,'2083-01-05','Active','Regular student');",
                    ("@r", n.ToString()), ("@adm", admission), ("@n", fullName), ("@g", gender), ("@dob", (2008 + (i % 5)).ToString() + "-" + ((i % 9) + 1).ToString("00") + "-" + ((i % 20) + 1).ToString("00")), ("@cit", "CIT-2083-" + n.ToString("000")), ("@blood", new[] {"A+","B+","O+","AB+"}[i % 4]), ("@ward", ((i % 8) + 1).ToString()), ("@ph", phone), ("@email", "student" + n + "@student.ssschool.edu.np"), ("@fn", firstNames[(i + 5) % firstNames.Length] + " " + lastNames[(i + 2) % lastNames.Length]), ("@fp", parentPhone), ("@mn", firstNames[(i + 11) % firstNames.Length] + " " + lastNames[(i + 4) % lastNames.Length]), ("@mp", "982" + (1000000 + i).ToString()), ("@gn", firstNames[(i + 5) % firstNames.Length] + " " + lastNames[(i + 2) % lastNames.Length]), ("@gp", parentPhone), ("@em", parentPhone), ("@sch", i % 10 == 0 ? "Partial Scholarship" : "None"), ("@cl", classId));
            }
            for (int student = 7; student <= 235; student++)
            {
                Exec("INSERT INTO Fees (StudentId,FeeType,TotalAmount,PaidAmount,DueDate,PaidDate,Status,Remarks) VALUES (@s,'Monthly Tuition Fee',2500,@paid,'2083-06-30','2083-06-25',@status,@remarks);", ("@s", student), ("@paid", student % 4 == 0 ? 2500 : 2000), ("@status", student % 4 == 0 ? "Paid" : "Partial"), ("@remarks", student % 4 == 0 ? "Paid in full" : "Rs. 500 balance"));
                for (int d = 1; d <= 5; d++)
                    Exec("INSERT OR IGNORE INTO Attendance (StudentId,AttendanceDate,Status,Remarks) VALUES (@s,@d,@st,'');", ("@s", student), ("@d", "2083-05-" + d.ToString("00")), ("@st", (student + d) % 13 == 0 ? "Absent" : "Present"));
            }
            Exec("INSERT INTO SchoolCalendarEvents (EventDate,Title,EventType,Description,IsHoliday) VALUES ('2026-08-15','Independence Day / School Holiday','Holiday','School closed - national holiday',1);");
            Exec("INSERT INTO SchoolCalendarEvents (EventDate,Title,EventType,Description,IsHoliday) VALUES ('2026-08-20','Parent-Teacher Meeting','Meeting','Monthly progress discussion with parents',0);");
            Exec("INSERT INTO SchoolCalendarEvents (EventDate,Title,EventType,Description,IsHoliday) VALUES ('2026-08-25','First Terminal Examination','Examination','Class-wise terminal examination begins',0);");
            Exec("INSERT INTO SchoolCalendarEvents (EventDate,Title,EventType,Description,IsHoliday) VALUES ('2026-09-05','Teachers Day Program','Event','School cultural and appreciation program',0);");
            Exec("INSERT INTO SchoolCalendarEvents (EventDate,Title,EventType,Description,IsHoliday) VALUES ('2026-09-15','School Sports Day','Sports','Annual inter-house sports activities',0);");
            // Demo staff attendance for the seeded staff so the dashboard is useful immediately.
            string staffToday = DateTime.Today.ToString("yyyy-MM-dd");
            for (int teacher = 1; teacher <= 29; teacher++)
                Exec("INSERT OR IGNORE INTO StaffAttendance (TeacherId,AttendanceDate,Status,Remarks) VALUES (@t,@d,@s,'');",
                    ("@t", teacher), ("@d", staffToday), ("@s", teacher % 11 == 0 ? "Absent" : (teacher % 17 == 0 ? "Leave" : "Present")));
            tx.Commit();
        }
        public static string HashPassword(string plainText){using var sha=SHA256.Create();var bytes=sha.ComputeHash(Encoding.UTF8.GetBytes(plainText));var sb=new StringBuilder();foreach(var b in bytes)sb.Append(b.ToString("x2"));return sb.ToString();}
        public static DataTable ExecuteQuery(string sql,params SqliteParameter[] pars){using var conn=GetConnection();using var cmd=conn.CreateCommand();cmd.CommandText=sql;if(pars!=null)cmd.Parameters.AddRange(pars);using var reader=cmd.ExecuteReader();var table=new DataTable();table.Load(reader);return table;}
        public static int ExecuteNonQuery(string sql,params SqliteParameter[] pars){using var conn=GetConnection();using var cmd=conn.CreateCommand();cmd.CommandText=sql;if(pars!=null)cmd.Parameters.AddRange(pars);return cmd.ExecuteNonQuery();}
        public static object ExecuteScalar(string sql,params SqliteParameter[] pars){using var conn=GetConnection();using var cmd=conn.CreateCommand();cmd.CommandText=sql;if(pars!=null)cmd.Parameters.AddRange(pars);return cmd.ExecuteScalar();}
        public static SqliteParameter P(string name,object value)=>new SqliteParameter(name,value??DBNull.Value);
    }
}

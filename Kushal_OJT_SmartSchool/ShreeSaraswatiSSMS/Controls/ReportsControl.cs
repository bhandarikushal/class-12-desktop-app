using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using ShreeSaraswatiSSMS.Data;
using ShreeSaraswatiSSMS.Helpers;

namespace ShreeSaraswatiSSMS.Controls
{
    public class ReportsControl : UserControl
    {
        private ComboBox studentCombo, examCombo, feeCombo;
        private DataTable students, exams, fees;
        private PrintDocument printDocument;
        private string printMode = "marksheet";
        private int selectedStudentId;
        private int selectedExamId;
        private int selectedFeeId;

        public ReportsControl()
        {
            BuildUi(); LoadLookups();
        }

        private void BuildUi()
        {
            Dock=DockStyle.Fill; BackColor=UITheme.LightGray; Padding=new Padding(24);
            Controls.Add(UITheme.SectionTitle("Reports & Printing"));
            Controls[0].Location=new Point(24,20);
            var info=new Label{Text="Generate official-style student marksheets, fee bills and student profiles.",AutoSize=true,Location=new Point(26,57),ForeColor=UITheme.TextMuted,Font=UITheme.FontBody}; Controls.Add(info);
            var card=new Panel{BackColor=Color.White,Location=new Point(24,95),Size=new Size(720,420),Anchor=AnchorStyles.Top|AnchorStyles.Left}; Controls.Add(card);
            AddLabel(card,"Student Marksheet",24,25); studentCombo=new ComboBox{Location=new Point(24,55),Width=620,DropDownStyle=ComboBoxStyle.DropDownList}; UITheme.StyleCombo(studentCombo); card.Controls.Add(studentCombo);
            var examLabel=new Label{Text="Examination",AutoSize=true,Location=new Point(24,105),Font=UITheme.FontBodyBold}; card.Controls.Add(examLabel);
            examCombo=new ComboBox{Location=new Point(24,135),Width=620,DropDownStyle=ComboBoxStyle.DropDownList}; UITheme.StyleCombo(examCombo); card.Controls.Add(examCombo);
            var markBtn=new Button{Text="Preview / Print Marksheet",Location=new Point(24,190),Width=250,Height=42}; UITheme.StylePrimaryButton(markBtn); markBtn.Click+=(s,e)=>PrintMarksheet(); card.Controls.Add(markBtn);
            AddLabel(card,"Fee Bill / Receipt",24,250); feeCombo=new ComboBox{Location=new Point(24,280),Width=620,DropDownStyle=ComboBoxStyle.DropDownList}; UITheme.StyleCombo(feeCombo); card.Controls.Add(feeCombo);
            var billBtn=new Button{Text="Preview / Print Fee Bill",Location=new Point(24,335),Width=250,Height=42}; UITheme.StylePrimaryButton(billBtn); billBtn.Click+=(s,e)=>PrintBill(); card.Controls.Add(billBtn);
            var profileBtn=new Button{Text="Print Student Profile",Location=new Point(300,190),Width=200,Height=42}; UITheme.StyleSecondaryButton(profileBtn); profileBtn.Click+=(s,e)=>PrintProfile(); card.Controls.Add(profileBtn);
            printDocument=new PrintDocument(); printDocument.DefaultPageSettings.Landscape=false; printDocument.PrintPage+=PrintPage;
        }
        private void AddLabel(Control parent,string text,int x,int y){parent.Controls.Add(new Label{Text=text,AutoSize=true,Location=new Point(x,y),Font=UITheme.FontBodyBold,ForeColor=UITheme.Navy});}
        private void LoadLookups()
        {
            students=Db.ExecuteQuery("SELECT Id,AdmissionNo || ' - ' || FullName AS DisplayName FROM Students ORDER BY FullName"); studentCombo.DataSource=students; studentCombo.DisplayMember="DisplayName"; studentCombo.ValueMember="Id";
            exams=Db.ExecuteQuery("SELECT Id,ExamName || ' - ' || COALESCE(Term,'') AS DisplayName FROM Exams ORDER BY ExamDate DESC"); examCombo.DataSource=exams; examCombo.DisplayMember="DisplayName"; examCombo.ValueMember="Id";
            fees=Db.ExecuteQuery("SELECT f.Id,s.FullName || ' - ' || f.FeeType || ' - Rs. ' || printf('%.2f',f.TotalAmount) AS DisplayName FROM Fees f INNER JOIN Students s ON s.Id=f.StudentId ORDER BY f.Id DESC"); feeCombo.DataSource=fees; feeCombo.DisplayMember="DisplayName"; feeCombo.ValueMember="Id";
        }
        private int ComboId(ComboBox c)=>c.SelectedValue==null?0:Convert.ToInt32(c.SelectedValue);
        private void StartPrint(string mode){printMode=mode; selectedStudentId=ComboId(studentCombo); selectedExamId=ComboId(examCombo); selectedFeeId=ComboId(feeCombo); if(selectedStudentId==0){MessageBox.Show("Please select a student.");return;} using(var dlg=new PrintPreviewDialog()){dlg.Document=printDocument;dlg.Width=1100;dlg.Height=750;dlg.ShowDialog(FindForm());}}
        private void PrintMarksheet(){StartPrint("marksheet");}
        private void PrintBill(){selectedFeeId=ComboId(feeCombo); if(selectedFeeId==0){MessageBox.Show("Please select a fee bill.");return;} printMode="bill"; using(var dlg=new PrintPreviewDialog()){dlg.Document=printDocument;dlg.Width=1100;dlg.Height=750;dlg.ShowDialog(FindForm());}}
        private void PrintProfile(){StartPrint("profile");}
        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias; var g=e.Graphics; float y=45; float left=55; var titleFont=new Font("Segoe UI",20,FontStyle.Bold); var head=new Font("Segoe UI",11,FontStyle.Bold); var body=new Font("Segoe UI",10); var small=new Font("Segoe UI",9);
            g.DrawString("SHREE SARASWATI SECONDARY SCHOOL",titleFont,Brushes.Black,left,y); y+=34; g.DrawString("Satyawati Rural Municipality, Gulmi, Lumbini Province, Nepal",body,Brushes.Black,left,y); y+=28; g.DrawLine(Pens.Black,left,y,750,y); y+=25;
            if(printMode=="marksheet") DrawMarksheet(g,ref y,left,head,body,small); else if(printMode=="bill") DrawBill(g,ref y,left,head,body,small); else DrawProfile(g,ref y,left,head,body,small);
            g.DrawString("Generated by School Management System",small,Brushes.Gray,left,1080); e.HasMorePages=false;
        }
        private void DrawMarksheet(Graphics g,ref float y,float x,Font h,Font b,Font s)
        {
            var dt=Db.ExecuteQuery("SELECT s.*,c.ClassName || ' - ' || c.Section AS ClassName FROM Students s LEFT JOIN Classes c ON c.Id=s.ClassId WHERE s.Id=@id",Db.P("@id",selectedStudentId)); if(dt.Rows.Count==0)return; var r=dt.Rows[0];
            g.DrawString("STUDENT MARKSHEET",new Font("Segoe UI",16,FontStyle.Bold),Brushes.Black,x,y); y+=34; g.DrawString($"Name: {r["FullName"]}    Admission No: {r["AdmissionNo"]}    Roll No: {r["RollNo"]}",b,Brushes.Black,x,y); y+=23; g.DrawString($"Class: {r["ClassName"]}    DOB: {r["DateOfBirth"]}    Blood Group: {r["BloodGroup"]}",b,Brushes.Black,x,y); y+=32;
            var result=Db.ExecuteQuery("SELECT sub.SubjectName,sub.FullMarks,sub.PassMarks,r.MarksObtained FROM Results r INNER JOIN Subjects sub ON sub.Id=r.SubjectId WHERE r.StudentId=@sid AND r.ExamId=@eid ORDER BY sub.SubjectName",Db.P("@sid",selectedStudentId),Db.P("@eid",selectedExamId));
            float[] widths={250,110,110,130}; string[] heads={"Subject","Full Marks","Pass Marks","Marks Obtained"}; float xx=x; for(int i=0;i<4;i++){g.DrawRectangle(Pens.Black,xx,y,widths[i],30);g.DrawString(heads[i],s,Brushes.Black,xx+5,y+7);xx+=widths[i];} y+=30; double total=0,full=0; foreach(DataRow rr in result.Rows){xx=x; string[] vals={rr["SubjectName"].ToString(),rr["FullMarks"].ToString(),rr["PassMarks"].ToString(),rr["MarksObtained"].ToString()}; for(int i=0;i<4;i++){g.DrawRectangle(Pens.Black,xx,y,widths[i],28);g.DrawString(vals[i],b,Brushes.Black,xx+5,y+6);xx+=widths[i];} total+=Convert.ToDouble(rr["MarksObtained"]); full+=Convert.ToDouble(rr["FullMarks"]); y+=28; }
            double percent=full>0?total/full*100:0; y+=18; string grade=percent>=80?"A+":percent>=70?"A":percent>=60?"B+":percent>=50?"B":percent>=40?"C+":percent>=35?"C":"NG"; g.DrawString($"Total: {total:0.##} / {full:0.##}    Percentage: {percent:0.00}%    Grade: {grade}",h,Brushes.Black,x,y); y+=30; g.DrawString("Result: "+(grade=="NG"?"Not Graded / Needs Improvement":"PASS"),h,Brushes.Black,x,y); y+=55; g.DrawString("Class Teacher: ____________________",b,Brushes.Black,x,y); g.DrawString("Principal: ____________________",b,Brushes.Black,500,y);
        }
        private void DrawBill(Graphics g,ref float y,float x,Font h,Font b,Font s)
        {
            var dt=Db.ExecuteQuery("SELECT f.*,s.FullName,s.AdmissionNo,c.ClassName || ' - ' || c.Section AS ClassName FROM Fees f INNER JOIN Students s ON s.Id=f.StudentId LEFT JOIN Classes c ON c.Id=s.ClassId WHERE f.Id=@id",Db.P("@id",selectedFeeId)); if(dt.Rows.Count==0)return; var r=dt.Rows[0]; g.DrawString("FEE BILL / PAYMENT RECEIPT",new Font("Segoe UI",16,FontStyle.Bold),Brushes.Black,x,y); y+=38; g.DrawString($"Receipt No: FEE-{r["Id"]}    Date: {r["PaidDate"]}",b,Brushes.Black,x,y); y+=25; g.DrawString($"Student: {r["FullName"]}    Admission No: {r["AdmissionNo"]}",b,Brushes.Black,x,y); y+=25; g.DrawString($"Class: {r["ClassName"]}",b,Brushes.Black,x,y); y+=35;
            string[] heads={"Description","Total","Paid","Balance"}; float[] w={330,120,120,120}; float xx=x; for(int i=0;i<4;i++){g.DrawRectangle(Pens.Black,xx,y,w[i],30);g.DrawString(heads[i],s,Brushes.Black,xx+5,y+7);xx+=w[i];} y+=30; double total=Convert.ToDouble(r["TotalAmount"]),paid=Convert.ToDouble(r["PaidAmount"]),bal=total-paid; string[] vals={r["FeeType"].ToString(),$"Rs. {total:0.00}",$"Rs. {paid:0.00}",$"Rs. {bal:0.00}"}; xx=x; for(int i=0;i<4;i++){g.DrawRectangle(Pens.Black,xx,y,w[i],32);g.DrawString(vals[i],b,Brushes.Black,xx+5,y+8);xx+=w[i];} y+=50; g.DrawString("Payment Status: "+r["Status"],h,Brushes.Black,x,y); y+=28; g.DrawString("Remarks: "+r["Remarks"],b,Brushes.Black,x,y); y+=70; g.DrawString("Cashier Signature: ____________________",b,Brushes.Black,x,y); g.DrawString("Parent/Student Signature: ____________________",b,Brushes.Black,400,y);
        }
        private void DrawProfile(Graphics g,ref float y,float x,Font h,Font b,Font s)
        {
            var dt=Db.ExecuteQuery("SELECT s.*,c.ClassName || ' - ' || c.Section AS ClassName FROM Students s LEFT JOIN Classes c ON c.Id=s.ClassId WHERE s.Id=@id",Db.P("@id",selectedStudentId)); if(dt.Rows.Count==0)return; var r=dt.Rows[0]; g.DrawString("STUDENT PROFILE",new Font("Segoe UI",16,FontStyle.Bold),Brushes.Black,x,y); y+=35; string[] labels={"Full Name","Admission No","Roll No","Gender","Date of Birth","Birth Place","Nationality","Citizenship No","Blood Group","Class","Phone","Email","Father","Father Phone","Father Occupation","Mother","Mother Phone","Mother Occupation","Guardian","Guardian Phone","Address","Municipality / Ward","District / Province","Previous School","Transport","Scholarship","Status"}; string[] vals={r["FullName"].ToString(),r["AdmissionNo"].ToString(),r["RollNo"].ToString(),r["Gender"].ToString(),r["DateOfBirth"].ToString(),r["BirthPlace"].ToString(),r["Nationality"].ToString(),r["CitizenshipNo"].ToString(),r["BloodGroup"].ToString(),r["ClassName"].ToString(),r["Phone"].ToString(),r["Email"].ToString(),r["FatherName"].ToString(),r["FatherPhone"].ToString(),r["FatherOccupation"].ToString(),r["MotherName"].ToString(),r["MotherPhone"].ToString(),r["MotherOccupation"].ToString(),r["GuardianName"].ToString(),r["GuardianPhone"].ToString(),r["Address"].ToString(),r["Municipality"].ToString()+" / "+r["WardNo"].ToString(),r["District"].ToString()+" / "+r["Province"].ToString(),r["PreviousSchool"].ToString(),r["TransportMode"].ToString(),r["ScholarshipStatus"].ToString(),r["Status"].ToString()}; for(int i=0;i<labels.Length;i++){g.DrawString(labels[i]+":",b,Brushes.Black,x,y);g.DrawString(vals[i],s,Brushes.Black,x+170,y);y+=25;if(y>1020){g.DrawString("Continued...",s,Brushes.Gray,x,y);break;}} }
    }
}

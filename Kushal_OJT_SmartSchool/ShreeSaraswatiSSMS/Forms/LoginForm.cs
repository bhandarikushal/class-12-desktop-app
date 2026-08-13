using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using ShreeSaraswatiSSMS.Data;
using ShreeSaraswatiSSMS.Helpers;
using ShreeSaraswatiSSMS.Models;
namespace ShreeSaraswatiSSMS.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUsername, txtPassword;
        private Label lblError;
        private Button btnLogin;
        private CheckBox chkShowPassword;
        public LoginForm(){BuildUi();}
        private void BuildUi()
        {
            Text="Shree Saraswati Secondary School - Login";StartPosition=FormStartPosition.CenterScreen;Size=new Size(920,560);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;BackColor=Color.White;
            var leftPanel=new Panel{Dock=DockStyle.Left,Width=420,BackColor=UITheme.Navy};
            var lblBadge=new Label{Text="SS",Font=new Font("Segoe UI",30F,FontStyle.Bold),ForeColor=UITheme.Gold,AutoSize=false,Size=new Size(90,90),TextAlign=ContentAlignment.MiddleCenter,BorderStyle=BorderStyle.None,Location=new Point(165,70)};
            lblBadge.Paint+=(s,e)=>{using var pen=new Pen(UITheme.Gold,3);e.Graphics.DrawEllipse(pen,1,1,lblBadge.Width-3,lblBadge.Height-3);};
            var lblSchoolName=new Label{Text="Shree Saraswati\nSecondary School",Font=new Font("Segoe UI",20F,FontStyle.Bold),ForeColor=Color.White,TextAlign=ContentAlignment.MiddleCenter,Location=new Point(30,180),Size=new Size(360,90)};
            var lblTagline=new Label{Text="\u201CKnowledge is the true ornament\u201D",Font=new Font("Segoe UI",10.5F,FontStyle.Italic),ForeColor=Color.FromArgb(210,220,235),TextAlign=ContentAlignment.MiddleCenter,Location=new Point(30,270),Size=new Size(360,30)};
            var lblSystem=new Label{Text="SCHOOL MANAGEMENT SYSTEM",Font=new Font("Segoe UI",10F,FontStyle.Bold),ForeColor=UITheme.Gold,TextAlign=ContentAlignment.MiddleCenter,Location=new Point(30,340),Size=new Size(360,24)};
            var lblFooter=new Label{Text="\u00A9 Shree Saraswati Secondary School",Font=UITheme.FontSmall,ForeColor=Color.FromArgb(150,165,185),TextAlign=ContentAlignment.MiddleCenter,Dock=DockStyle.Bottom,Height=40};
            leftPanel.Controls.Add(lblBadge);leftPanel.Controls.Add(lblSchoolName);leftPanel.Controls.Add(lblTagline);leftPanel.Controls.Add(lblSystem);leftPanel.Controls.Add(lblFooter);
            var rightPanel=new Panel{Dock=DockStyle.Fill,BackColor=Color.White,Padding=new Padding(60,90,60,40)};
            var lblWelcome=new Label{Text="Welcome Back",Font=new Font("Segoe UI",22F,FontStyle.Bold),ForeColor=UITheme.TextDark,AutoSize=true,Location=new Point(60,60)};
            var lblSub=new Label{Text="Sign in to manage your school records",Font=UITheme.FontBody,ForeColor=UITheme.TextMuted,AutoSize=true,Location=new Point(62,105)};
            var lblUser=new Label{Text="Username",Font=UITheme.FontBodyBold,ForeColor=UITheme.TextDark,AutoSize=true,Location=new Point(62,160)};
            txtUsername=new TextBox{Location=new Point(62,182),Width=380,Height=32};UITheme.StyleTextBox(txtUsername);txtUsername.Text="admin";
            var lblPass=new Label{Text="Password",Font=UITheme.FontBodyBold,ForeColor=UITheme.TextDark,AutoSize=true,Location=new Point(62,226)};
            txtPassword=new TextBox{Location=new Point(62,248),Width=380,Height=32,UseSystemPasswordChar=true};UITheme.StyleTextBox(txtPassword);txtPassword.Text="admin123";txtPassword.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter)BtnLogin_Click(s,e);};
            chkShowPassword=new CheckBox{Text="Show password",Location=new Point(62,288),AutoSize=true,Font=UITheme.FontSmall,ForeColor=UITheme.TextMuted};chkShowPassword.CheckedChanged+=(s,e)=>txtPassword.UseSystemPasswordChar=!chkShowPassword.Checked;
            btnLogin=new Button{Text="SIGN IN",Location=new Point(62,330),Width=380,Height=42};UITheme.StylePrimaryButton(btnLogin);btnLogin.Click+=BtnLogin_Click;
            lblError=new Label{Text="",ForeColor=UITheme.Danger,Font=UITheme.FontSmall,AutoSize=false,Location=new Point(62,382),Size=new Size(380,40)};
            var lblHint=new Label{Text="Default admin login — Username: admin   Password: admin123",Font=UITheme.FontSmall,ForeColor=UITheme.TextMuted,AutoSize=true,Location=new Point(62,440)};
            rightPanel.Controls.Add(lblWelcome);rightPanel.Controls.Add(lblSub);rightPanel.Controls.Add(lblUser);rightPanel.Controls.Add(txtUsername);rightPanel.Controls.Add(lblPass);rightPanel.Controls.Add(txtPassword);rightPanel.Controls.Add(chkShowPassword);rightPanel.Controls.Add(btnLogin);rightPanel.Controls.Add(lblError);rightPanel.Controls.Add(lblHint);Controls.Add(rightPanel);Controls.Add(leftPanel);AcceptButton=btnLogin;
        }
        private void BtnLogin_Click(object sender,EventArgs e)
        {
            lblError.Text="";string username=txtUsername.Text.Trim(),password=txtPassword.Text;
            if(string.IsNullOrWhiteSpace(username)||string.IsNullOrWhiteSpace(password)){lblError.Text="Please enter both username and password.";return;}
            try
            {
                var hash=Db.HashPassword(password);var table=Db.ExecuteQuery("SELECT Id, Username, FullName, Role, IsActive FROM Users WHERE Username = @u AND PasswordHash = @p;",Db.P("@u",username),Db.P("@p",hash));
                if(table.Rows.Count==0){lblError.Text="Invalid username or password.";return;}
                var row=table.Rows[0];if(Convert.ToInt32(row["IsActive"])==0){lblError.Text="This account has been disabled. Contact the administrator.";return;}
                CurrentUser.Id=Convert.ToInt32(row["Id"]);CurrentUser.Username=row["Username"].ToString();CurrentUser.FullName=row["FullName"].ToString();CurrentUser.Role=row["Role"].ToString();
                var main=new MainForm();Hide();main.FormClosed+=(s2,e2)=>Close();main.Show();
            }
            catch(SqliteException ex){lblError.Text="Database error: "+ex.Message;}
        }
    }
}

using System.Drawing;
using System.Windows.Forms;
namespace ShreeSaraswatiSSMS.Helpers
{
    public static class UITheme
    {
        public static readonly Color Navy=Color.FromArgb(16,40,74), NavyDark=Color.FromArgb(10,26,51), Maroon=Color.FromArgb(122,22,32), Gold=Color.FromArgb(212,175,55), LightGray=Color.FromArgb(244,246,249), CardWhite=Color.White, TextDark=Color.FromArgb(33,37,41), TextMuted=Color.FromArgb(108,117,125), Success=Color.FromArgb(34,139,87), Danger=Color.FromArgb(178,34,52), Info=Color.FromArgb(33,118,174), Border=Color.FromArgb(222,226,230);
        public static readonly Font FontHeader=new Font("Segoe UI",18F,FontStyle.Bold), FontSubHeader=new Font("Segoe UI",12F,FontStyle.Bold), FontBody=new Font("Segoe UI",10F), FontBodyBold=new Font("Segoe UI",10F,FontStyle.Bold), FontSmall=new Font("Segoe UI",9F), FontBrand=new Font("Segoe UI Semibold",16F,FontStyle.Bold);
        public static void StylePrimaryButton(Button b){b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;b.BackColor=Navy;b.ForeColor=Color.White;b.Font=FontBodyBold;b.Cursor=Cursors.Hand;b.Height=36;b.FlatAppearance.MouseOverBackColor=NavyDark;}
        public static void StyleSecondaryButton(Button b){b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=1;b.FlatAppearance.BorderColor=Border;b.BackColor=Color.White;b.ForeColor=TextDark;b.Font=FontBodyBold;b.Cursor=Cursors.Hand;b.Height=36;b.FlatAppearance.MouseOverBackColor=LightGray;}
        public static void StyleDangerButton(Button b){b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;b.BackColor=Danger;b.ForeColor=Color.White;b.Font=FontBodyBold;b.Cursor=Cursors.Hand;b.Height=36;b.FlatAppearance.MouseOverBackColor=Color.FromArgb(150,24,38);}
        public static void StyleGrid(DataGridView g){g.BorderStyle=BorderStyle.None;g.BackgroundColor=Color.White;g.RowHeadersVisible=false;g.AllowUserToAddRows=false;g.AllowUserToDeleteRows=false;g.AllowUserToResizeRows=false;g.ReadOnly=true;g.SelectionMode=DataGridViewSelectionMode.FullRowSelect;g.MultiSelect=false;g.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;g.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing;g.ColumnHeadersHeight=38;g.RowTemplate.Height=32;g.EnableHeadersVisualStyles=false;g.ColumnHeadersDefaultCellStyle.BackColor=Navy;g.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;g.ColumnHeadersDefaultCellStyle.Font=FontBodyBold;g.ColumnHeadersDefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleLeft;g.DefaultCellStyle.Font=FontBody;g.DefaultCellStyle.SelectionBackColor=Color.FromArgb(212,224,240);g.DefaultCellStyle.SelectionForeColor=TextDark;g.DefaultCellStyle.Padding=new Padding(4);g.AlternatingRowsDefaultCellStyle.BackColor=LightGray;g.GridColor=Border;g.CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal;}
        public static void StyleTextBox(TextBox t){t.Font=FontBody;t.BorderStyle=BorderStyle.FixedSingle;}
        public static void StyleCombo(ComboBox c){c.Font=FontBody;c.FlatStyle=FlatStyle.Flat;c.DropDownStyle=ComboBoxStyle.DropDownList;}
        public static Panel CreateCard(int width,int height){var p=new Panel{Width=width,Height=height,BackColor=CardWhite,Padding=new Padding(16)};p.Paint+=(s,e)=>{using var pen=new Pen(Border);e.Graphics.DrawRectangle(pen,0,0,p.Width-1,p.Height-1);};return p;}
        public static Label SectionTitle(string text)=>new Label{Text=text,Font=FontHeader,ForeColor=Navy,AutoSize=true};
    }
}

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using ShreeSaraswatiSSMS.Data;
using ShreeSaraswatiSSMS.Helpers;

namespace ShreeSaraswatiSSMS.Controls
{
    public class CalendarControl : UserControl
    {
        private MonthCalendar calendar;
        private DataGridView eventsGrid;
        private Label selectedLabel;

        public CalendarControl()
        {
            BuildUi();
            LoadEvents();
        }

        private void BuildUi()
        {
            Dock=DockStyle.Fill; BackColor=UITheme.LightGray; Padding=new Padding(24);

            var title=UITheme.SectionTitle("School Calendar");
            title.Location=new Point(24,20); Controls.Add(title);
            Controls.Add(new Label { Text="Plan holidays, examinations, meetings, programs and important academic dates.", AutoSize=true, Font=UITheme.FontBody, ForeColor=UITheme.TextMuted, Location=new Point(26,57) });

            var left=new Panel { BackColor=Color.White, Location=new Point(24,95), Size=new Size(320,520), Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left };
            Controls.Add(left);
            calendar=new MonthCalendar { Location=new Point(18,18), MaxSelectionCount=1, CalendarDimensions=new Size(1,1) };
            calendar.DateChanged+=(s,e)=>LoadEvents();
            left.Controls.Add(calendar);
            selectedLabel=new Label { AutoSize=false, Width=280, Height=50, Font=UITheme.FontBodyBold, ForeColor=UITheme.Navy, Location=new Point(18,225), TextAlign=ContentAlignment.MiddleLeft };
            left.Controls.Add(selectedLabel);

            var add=new Button { Text="+ Add Event", Width=130, Height=38, Location=new Point(18,285) };
            UITheme.StylePrimaryButton(add); add.Click+=(s,e)=>AddEvent(); left.Controls.Add(add);
            var edit=new Button { Text="Edit Selected", Width=130, Height=38, Location=new Point(158,285) };
            UITheme.StyleSecondaryButton(edit); edit.Click+=(s,e)=>EditSelected(); left.Controls.Add(edit);
            var del=new Button { Text="Delete", Width=130, Height=38, Location=new Point(18,335) };
            UITheme.StyleDangerButton(del); del.Click+=(s,e)=>DeleteSelected(); left.Controls.Add(del);
            var today=new Button { Text="Go to Today", Width=130, Height=38, Location=new Point(158,335) };
            UITheme.StyleSecondaryButton(today); today.Click+=(s,e)=>{calendar.SetDate(DateTime.Today);}; left.Controls.Add(today);

            var legend=new Label { Text="● Holiday     ● Examination     ● Meeting / Event", AutoSize=false, Width=280, Height=55, Font=UITheme.FontSmall, ForeColor=UITheme.TextMuted, Location=new Point(18,395) };
            left.Controls.Add(legend);

            eventsGrid=new DataGridView { Location=new Point(365,95), Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right, AllowUserToAddRows=false, ReadOnly=true, AutoGenerateColumns=false, RowHeadersVisible=false, SelectionMode=DataGridViewSelectionMode.FullRowSelect };
            UITheme.StyleGrid(eventsGrid);
            eventsGrid.Columns.Add(new DataGridViewTextBoxColumn{Name="Id",DataPropertyName="Id",Visible=false});
            eventsGrid.Columns.Add(new DataGridViewTextBoxColumn{Name="Title",HeaderText="Event",DataPropertyName="Title",AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill});
            eventsGrid.Columns.Add(new DataGridViewTextBoxColumn{Name="Type",HeaderText="Type",DataPropertyName="EventType",Width=125});
            eventsGrid.Columns.Add(new DataGridViewTextBoxColumn{Name="Date",HeaderText="Date",DataPropertyName="EventDate",Width=105});
            eventsGrid.Columns.Add(new DataGridViewTextBoxColumn{Name="Description",HeaderText="Description",DataPropertyName="Description",Width=260});
            eventsGrid.Columns.Add(new DataGridViewCheckBoxColumn{Name="Holiday",HeaderText="Holiday",DataPropertyName="IsHoliday",Width=70});
            eventsGrid.DoubleClick+=(s,e)=>EditSelected();
            Controls.Add(eventsGrid);
        }

        private string SelectedDate()=>calendar.SelectionStart.ToString("yyyy-MM-dd");

        private void LoadEvents()
        {
            if(calendar==null || eventsGrid==null) return;
            string d=SelectedDate();
            selectedLabel.Text="Selected date:\r\n"+calendar.SelectionStart.ToString("dddd, dd MMMM yyyy");
            eventsGrid.DataSource=Db.ExecuteQuery("SELECT Id,Title,EventType,EventDate,Description,IsHoliday FROM SchoolCalendarEvents WHERE EventDate=@d ORDER BY IsHoliday DESC,Title",Db.P("@d",d));
            var allDates=Db.ExecuteQuery("SELECT EventDate FROM SchoolCalendarEvents ORDER BY EventDate");
            var bold=new System.Collections.Generic.List<DateTime>();
            foreach(DataRow r in allDates.Rows) { if(DateTime.TryParse(Convert.ToString(r["EventDate"]),out var dt)) bold.Add(dt.Date); }
            calendar.BoldedDates=bold.ToArray();
            calendar.UpdateBoldedDates();
        }

        private int SelectedId()
        {
            if(eventsGrid.SelectedRows.Count==0) return 0;
            return Convert.ToInt32(eventsGrid.SelectedRows[0].Cells["Id"].Value);
        }

        private void AddEvent(){OpenEditor(0);}
        private void EditSelected(){int id=SelectedId(); if(id==0){MessageBox.Show("Select an event first.");return;} OpenEditor(id);}
        private void DeleteSelected()
        {
            int id=SelectedId(); if(id==0){MessageBox.Show("Select an event first.");return;}
            if(MessageBox.Show("Delete this calendar event?","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
            { Db.ExecuteNonQuery("DELETE FROM SchoolCalendarEvents WHERE Id=@id",Db.P("@id",id)); LoadEvents(); }
        }

        private void OpenEditor(int id)
        {
            DataRow row=null;
            if(id>0)
            {
                var dt=Db.ExecuteQuery("SELECT * FROM SchoolCalendarEvents WHERE Id=@id",Db.P("@id",id));
                if(dt.Rows.Count>0) row=dt.Rows[0];
            }
            using(var f=new CalendarEventForm(row, calendar.SelectionStart))
            {
                if(f.ShowDialog(FindForm())==DialogResult.OK)
                {
                    if(id==0)
                        Db.ExecuteNonQuery("INSERT INTO SchoolCalendarEvents (EventDate,Title,EventType,Description,IsHoliday) VALUES (@d,@t,@ty,@ds,@h)",Db.P("@d",f.EventDate.ToString("yyyy-MM-dd")),Db.P("@t",f.EventTitle),Db.P("@ty",f.EventType),Db.P("@ds",f.EventDescription),Db.P("@h",f.IsHoliday?1:0));
                    else
                        Db.ExecuteNonQuery("UPDATE SchoolCalendarEvents SET EventDate=@d,Title=@t,EventType=@ty,Description=@ds,IsHoliday=@h WHERE Id=@id",Db.P("@d",f.EventDate.ToString("yyyy-MM-dd")),Db.P("@t",f.EventTitle),Db.P("@ty",f.EventType),Db.P("@ds",f.EventDescription),Db.P("@h",f.IsHoliday?1:0),Db.P("@id",id));
                    calendar.SetDate(f.EventDate); LoadEvents();
                }
            }
        }
    }

    internal sealed class CalendarEventForm : Form
    {
        private DateTimePicker date;
        private TextBox title, description;
        private ComboBox type;
        private CheckBox holiday;
        public DateTime EventDate=>date.Value.Date;
        public string EventTitle=>title.Text.Trim();
        public string EventType=>Convert.ToString(type.SelectedItem);
        public string EventDescription=>description.Text.Trim();
        public bool IsHoliday=>holiday.Checked;

        public CalendarEventForm(DataRow row, DateTime selected)
        {
            Text=row==null?"Add Calendar Event":"Edit Calendar Event";
            StartPosition=FormStartPosition.CenterParent; Size=new Size(560,430); FormBorderStyle=FormBorderStyle.FixedDialog; MaximizeBox=false; MinimizeBox=false;
            BackColor=UITheme.LightGray;
            date=new DateTimePicker{Location=new Point(150,25),Width=300,Format=DateTimePickerFormat.Short};
            title=new TextBox{Location=new Point(150,70),Width=300};
            type=new ComboBox{Location=new Point(150,115),Width=300,DropDownStyle=ComboBoxStyle.DropDownList};
            type.Items.AddRange(new[]{"School Event","Holiday","Examination","Meeting","Sports","Program"});
            description=new TextBox{Location=new Point(150,160),Width=300,Height=85,Multiline=true,ScrollBars=ScrollBars.Vertical};
            holiday=new CheckBox{Text="School Holiday / Closed",Location=new Point(150,260),AutoSize=true};
            Controls.Add(new Label{Text="Date",AutoSize=true,Location=new Point(30,29)});
            Controls.Add(new Label{Text="Event Title",AutoSize=true,Location=new Point(30,74)});
            Controls.Add(new Label{Text="Event Type",AutoSize=true,Location=new Point(30,119)});
            Controls.Add(new Label{Text="Description",AutoSize=true,Location=new Point(30,164)});
            Controls.Add(date);Controls.Add(title);Controls.Add(type);Controls.Add(description);Controls.Add(holiday);
            var save=new Button{Text="Save",Width=110,Height=38,Location=new Point(230,305)};UITheme.StylePrimaryButton(save);save.Click+=(s,e)=>{if(string.IsNullOrWhiteSpace(title.Text)){MessageBox.Show("Enter an event title.");return;}DialogResult=DialogResult.OK;Close();};Controls.Add(save);
            var cancel=new Button{Text="Cancel",Width=110,Height=38,Location=new Point(350,305)};UITheme.StyleSecondaryButton(cancel);cancel.Click+=(s,e)=>{DialogResult=DialogResult.Cancel;Close();};Controls.Add(cancel);
            date.Value=selected;
            type.SelectedIndex=0;
            if(row!=null){date.Value=DateTime.Parse(Convert.ToString(row["EventDate"]));title.Text=Convert.ToString(row["Title"]);type.SelectedItem=Convert.ToString(row["EventType"]);description.Text=Convert.ToString(row["Description"]);holiday.Checked=Convert.ToInt32(row["IsHoliday"])==1;}
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using ShreeSaraswatiSSMS.Data;
using ShreeSaraswatiSSMS.Helpers;

namespace ShreeSaraswatiSSMS.Controls
{
    public sealed class EntityField
    {
        public string Name { get; set; }
        public string Label { get; set; }
        public bool Required { get; set; }
        public string[] Options { get; set; }
        public string LookupSql { get; set; }
        public string LookupIdColumn { get; set; }
        public string LookupTextColumn { get; set; }
        public bool Multiline { get; set; }
    }

    public class EntityPage : UserControl
    {
        private readonly string _title;
        private readonly string _subtitle;
        private readonly string _selectSql;
        private readonly string _searchColumn;
        private readonly string _insertSql;
        private readonly string _updateSql;
        private readonly string _deleteSql;
        private readonly List<EntityField> _fields;
        private readonly string _idColumn;
        private DataGridView _grid;
        private TextBox _search;
        private Label _count;

        public EntityPage(string title, string subtitle, string selectSql, string searchColumn,
            string idColumn, string insertSql, string updateSql, string deleteSql,
            IEnumerable<EntityField> fields)
        {
            _title = title;
            _subtitle = subtitle;
            _selectSql = selectSql.Trim().TrimEnd(';');
            _searchColumn = searchColumn;
            _idColumn = idColumn;
            _insertSql = insertSql;
            _updateSql = updateSql;
            _deleteSql = deleteSql;
            _fields = new List<EntityField>(fields);
            BuildUi();
            RefreshData();
        }

        private void BuildUi()
        {
            Dock = DockStyle.Fill;
            BackColor = UITheme.LightGray;
            Padding = new Padding(24);

            var title = UITheme.SectionTitle(_title);
            title.Location = new Point(24, 20);
            Controls.Add(title);

            var sub = new Label
            {
                Text = _subtitle,
                Font = UITheme.FontBody,
                ForeColor = UITheme.TextMuted,
                AutoSize = true,
                Location = new Point(26, 57)
            };
            Controls.Add(sub);

            _search = new TextBox { Width = 250, Height = 32, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            UITheme.StyleTextBox(_search);
            _search.PlaceholderText = "Search...";
            _search.Location = new Point(Width - 420, 20);
            _search.TextChanged += (s, e) => RefreshData();
            Controls.Add(_search);

            var refresh = new Button { Text = "Refresh", Width = 90, Height = 36, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            UITheme.StyleSecondaryButton(refresh);
            refresh.Location = new Point(Width - 160, 18);
            refresh.Click += (s, e) => RefreshData();
            Controls.Add(refresh);

            var add = new Button { Text = "+ Add", Width = 90, Height = 36, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            UITheme.StylePrimaryButton(add);
            add.Location = new Point(Width - 255, 18);
            add.Click += (s, e) => EditRecord(null);
            Controls.Add(add);

            var edit = new Button { Text = "Edit", Width = 75, Height = 34 };
            UITheme.StyleSecondaryButton(edit);
            edit.Click += (s, e) => EditSelected();

            var del = new Button { Text = "Delete", Width = 80, Height = 34 };
            UITheme.StyleDangerButton(del);
            del.Click += (s, e) => DeleteSelected();

            _count = new Label { AutoSize = true, Font = UITheme.FontSmall, ForeColor = UITheme.TextMuted, Padding = new Padding(8, 8, 0, 0) };

            var footer = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 48,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.White,
                Padding = new Padding(6),
                WrapContents = false
            };
            footer.Controls.Add(add);
            footer.Controls.Add(edit);
            footer.Controls.Add(del);
            footer.Controls.Add(_count);
            Controls.Add(footer);

            _grid = new DataGridView { Location = new Point(24, 85), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UITheme.StyleGrid(_grid);
            _grid.DoubleClick += (s, e) => EditSelected();
            _grid.CellFormatting += Grid_CellFormatting;
            Controls.Add(_grid);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_search != null)
            {
                _search.Location = new Point(Math.Max(300, Width - 420), 20);
            }
        }

        private void RefreshData()
        {
            try
            {
                string sql = _selectSql;
                var parameters = new List<Microsoft.Data.Sqlite.SqliteParameter>();
                if (!string.IsNullOrWhiteSpace(_searchColumn) && !string.IsNullOrWhiteSpace(_search?.Text))
                {
                    sql += " WHERE lower(" + _searchColumn + ") LIKE lower(@search)";
                    parameters.Add(Db.P("@search", "%" + _search.Text.Trim() + "%"));
                }
                // All entity SELECT statements put the primary-key Id in the first column.
                // Use the selected column position instead of the bare name because joined
                // pages (Classes, Subjects, Attendance, Fees, Exams, Results) contain more
                // than one table with an Id column, which otherwise causes:
                // SQLite Error 1: ambiguous column name: Id
                sql += " ORDER BY 1 DESC";
                _grid.DataSource = Db.ExecuteQuery(sql, parameters.ToArray());
                if (_grid.Columns.Contains(_idColumn)) _grid.Columns[_idColumn].Visible = false;
                _count.Text = $"{_grid.Rows.Count} record(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, _title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null) return;
            if (e.Value is string s && s.Length > 70) e.Value = s.Substring(0, 67) + "...";
        }

        private void EditSelected()
        {
            if (_grid.CurrentRow == null) return;
            EditRecord(_grid.CurrentRow);
        }

        private void EditRecord(DataGridViewRow row)
        {
            bool editing = row != null;
            using var form = new Form
            {
                Text = editing ? "Edit " + _title : "Add " + _title,
                StartPosition = FormStartPosition.CenterParent,
                Size = new Size(560, Math.Min(760, 150 + _fields.Count * 58)),
                MinimumSize = new Size(520, 420),
                BackColor = Color.White,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24), AutoScroll = true };
            form.Controls.Add(panel);
            var table = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, Padding = new Padding(0) };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            panel.Controls.Add(table);

            var controls = new Dictionary<string, Control>();
            foreach (var field in _fields)
            {
                table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                var label = new Label { Text = field.Label + (field.Required ? " *" : ""), AutoSize = true, Font = UITheme.FontBodyBold, ForeColor = UITheme.TextDark, Margin = new Padding(0, 8, 10, 8) };
                table.Controls.Add(label);
                Control input;
                if (field.Options != null)
                {
                    var combo = new ComboBox { Dock = DockStyle.Fill };
                    UITheme.StyleCombo(combo);
                    combo.Items.AddRange(field.Options);
                    input = combo;
                }
                else if (!string.IsNullOrWhiteSpace(field.LookupSql))
                {
                    var combo = new ComboBox { Dock = DockStyle.Fill };
                    UITheme.StyleCombo(combo);
                    var dt = Db.ExecuteQuery(field.LookupSql);
                    combo.DisplayMember = field.LookupTextColumn;
                    combo.ValueMember = field.LookupIdColumn;
                    combo.DataSource = dt;
                    input = combo;
                }
                else if (field.Multiline)
                {
                    input = new TextBox { Dock = DockStyle.Fill, Multiline = true, Height = 70, ScrollBars = ScrollBars.Vertical };
                    UITheme.StyleTextBox((TextBox)input);
                }
                else
                {
                    input = new TextBox { Dock = DockStyle.Fill };
                    UITheme.StyleTextBox((TextBox)input);
                }
                controls[field.Name] = input;
                table.Controls.Add(input);
            }

            var save = new Button { Text = "Save", Width = 100, Height = 38 };
            UITheme.StylePrimaryButton(save);
            var cancel = new Button { Text = "Cancel", Width = 100, Height = 38 };
            UITheme.StyleSecondaryButton(cancel);
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 55, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 8, 0, 0) };
            buttons.Controls.Add(cancel); buttons.Controls.Add(save);
            form.Controls.Add(buttons);
            cancel.Click += (s, e) => form.DialogResult = DialogResult.Cancel;

            if (editing)
            {
                foreach (var field in _fields)
                {
                    if (!row.DataGridView.Columns.Contains(field.Name) || row.Cells[field.Name].Value == DBNull.Value) continue;
                    var value = row.Cells[field.Name].Value;
                    var c = controls[field.Name];
                    if (c is ComboBox combo)
                    {
                        if (field.Options != null) combo.SelectedItem = Convert.ToString(value);
                        else combo.SelectedValue = value;
                    }
                    else c.Text = Convert.ToString(value);
                }
            }

            save.Click += (s, e) =>
            {
                try
                {
                    var parameters = new List<Microsoft.Data.Sqlite.SqliteParameter>();
                    foreach (var field in _fields)
                    {
                        var value = GetValue(controls[field.Name], field);
                        if (field.Required && (value == null || string.IsNullOrWhiteSpace(Convert.ToString(value))))
                        {
                            MessageBox.Show($"{field.Label} is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        parameters.Add(Db.P("@" + field.Name, value ?? DBNull.Value));
                    }
                    if (editing)
                    {
                        var id = row.Cells[_idColumn].Value;
                        parameters.Add(Db.P("@Id", id));
                        Db.ExecuteNonQuery(_updateSql, parameters.ToArray());
                    }
                    else Db.ExecuteNonQuery(_insertSql, parameters.ToArray());
                    form.DialogResult = DialogResult.OK;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            form.AcceptButton = save;
            form.CancelButton = cancel;
            if (form.ShowDialog(FindForm()) == DialogResult.OK) RefreshData();
        }

        private static object GetValue(Control control, EntityField field)
        {
            if (control is ComboBox combo)
            {
                if (field.Options != null) return combo.SelectedItem?.ToString();
                return combo.SelectedValue == null || combo.SelectedValue == DBNull.Value ? null : combo.SelectedValue;
            }
            return control.Text.Trim();
        }

        private void DeleteSelected()
        {
            if (_grid.CurrentRow == null) return;
            var result = MessageBox.Show("Delete the selected record? This action cannot be undone.", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;
            try
            {
                Db.ExecuteNonQuery(_deleteSql, Db.P("@Id", _grid.CurrentRow.Cells[_idColumn].Value));
                RefreshData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Delete failed", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}

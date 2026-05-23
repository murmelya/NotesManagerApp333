using System;
using System.Drawing;
using System.Windows.Forms;
using NotesManagerApp333;

namespace NotesManagerApp
{
    public partial class Form2 : Form
    {
        private TextBox txtTitle;
        private DateTimePicker dtpReminder;
        private ComboBox cmbPriority;
        private CheckBox chkCompleted;
        private RichTextBox rtbContent;
        private Button btnSave, btnCancel;

        public Form2(Note note = null)
        {
            this.Width = 500;
            this.Height = 450;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label lblTitle = new Label() { Text = "Название:*", Left = 12, Top = 15, Width = 80 };
            txtTitle = new TextBox() { Left = 100, Top = 12, Width = 370 };

            Label lblDate = new Label() { Text = "Дата/время:", Left = 12, Top = 48, Width = 80 };
            dtpReminder = new DateTimePicker() { Left = 100, Top = 45, Width = 200, Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm", ShowUpDown = true };

            Label lblPriority = new Label() { Text = "Приоритет:", Left = 12, Top = 78, Width = 80 };
            cmbPriority = new ComboBox() { Left = 100, Top = 75, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPriority.Items.AddRange(new string[] { "Высокий", "Средний", "Низкий" });
            cmbPriority.Enabled = false;
            cmbPriority.SelectedIndex = 1;

            chkCompleted = new CheckBox() { Text = "Выполнено", Left = 100, Top = 105, Width = 100 };

            Label lblContent = new Label() { Text = "Текст заметки:", Left = 12, Top = 138, Width = 80 };
            rtbContent = new RichTextBox() { Left = 12, Top = 165, Width = 460, Height = 180 };

            btnSave = new Button() { Text = "Сохранить", Left = 150, Top = 360, Width = 90, Height = 35, DialogResult = DialogResult.OK };
            btnCancel = new Button() { Text = "Отмена", Left = 260, Top = 360, Width = 90, Height = 35, DialogResult = DialogResult.Cancel };

            this.Controls.Add(lblTitle);
            this.Controls.Add(txtTitle);
            this.Controls.Add(lblDate);
            this.Controls.Add(dtpReminder);
            this.Controls.Add(lblPriority);
            this.Controls.Add(cmbPriority);
            this.Controls.Add(chkCompleted);
            this.Controls.Add(lblContent);
            this.Controls.Add(rtbContent);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);

            if (note != null)
            {
                txtTitle.Text = note.Title;
                dtpReminder.Value = note.ReminderDate;
                cmbPriority.SelectedItem = note.Priority;
                chkCompleted.Checked = note.IsCompleted;
                rtbContent.Text = note.Content;
                this.Text = "Редактирование";
            }
            else
            {
                dtpReminder.Value = DateTime.Now.AddHours(1);
                this.Text = "Новая заметка";
            }
        }

        public Note GetNote()
        {
            return null;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using NotesManagerApp333;

namespace NotesManagerApp
{
    public partial class Form1 : Form
    {
        private List<Note> notes = new List<Note>();
        private string dataFile = "notes.json";
        private DataGridView dgvNotes;
        private Button btnAdd, btnEdit, btnDelete, btnDeleteCompleted, btnRefresh;
        private ComboBox cmbPriorityFilter;
        private CheckBox chkShowUnfinished;
        private TextBox txtSearch;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblTime, lblCount, lblFilePath;
        private Timer reminderTimer;

        public Form1()
        {
            this.Text = "Менеджер заметок";
            this.Width = 1000;
            this.Height = 600;
            this.StartPosition = FormStartPosition.CenterScreen;

            dgvNotes = new DataGridView();
            dgvNotes.Location = new Point(12, 100);
            dgvNotes.Width = 960;
            dgvNotes.Height = 400;
            dgvNotes.AllowUserToAddRows = false;
            dgvNotes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNotes.ReadOnly = true;
            dgvNotes.CellFormatting += DgvNotes_CellFormatting;
            dgvNotes.DoubleClick += BtnEdit_Click;

            btnAdd = new Button() { Text = "Добавить", Location = new Point(12, 12), Width = 100, Height = 35 };
            btnAdd.Click += BtnAdd_Click;

            btnEdit = new Button() { Text = "Редактировать", Location = new Point(118, 12), Width = 100, Height = 35 };
            btnEdit.Click += BtnEdit_Click;

            btnDelete = new Button() { Text = "Удалить", Location = new Point(224, 12), Width = 100, Height = 35 };
            btnDelete.Click += BtnDelete_Click;

            Label lblFilter = new Label() { Text = "Приоритет:", Location = new Point(560, 20), Width = 70 };
            cmbPriorityFilter = new ComboBox() { Location = new Point(630, 18), Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPriorityFilter.Items.AddRange(new string[] { "Все", "Высокий", "Средний", "Низкий" });
            cmbPriorityFilter.SelectedIndex = 0;
            cmbPriorityFilter.SelectedIndexChanged += (s, e) => RefreshGrid();

            chkShowUnfinished = new CheckBox() { Text = "Только невыполненные", Location = new Point(740, 20), Width = 150 };
            chkShowUnfinished.CheckedChanged += (s, e) => RefreshGrid();

            Label lblSearch = new Label() { Text = "Поиск:", Location = new Point(12, 65), Width = 50 };
            txtSearch = new TextBox() { Location = new Point(65, 62), Width = 200 };
            txtSearch.TextChanged += (s, e) => RefreshGrid();

            statusStrip = new StatusStrip();
            lblTime = new ToolStripStatusLabel("Время: ");
            lblCount = new ToolStripStatusLabel("Заметок: 0");
            lblFilePath = new ToolStripStatusLabel($"Файл: {dataFile}");
            statusStrip.Items.AddRange(new ToolStripStatusLabel[] { lblTime, lblCount, lblFilePath });

            this.Controls.Add(dgvNotes);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnEdit);
            this.Controls.Add(btnDelete);
            this.Controls.Add(btnDeleteCompleted);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(lblFilter);
            this.Controls.Add(cmbPriorityFilter);
            this.Controls.Add(chkShowUnfinished);
            this.Controls.Add(lblSearch);
            this.Controls.Add(txtSearch);
            this.Controls.Add(statusStrip);

            LoadNotes();
            Logger.Log("Запуск приложения");
            StartReminderTimer();
            StartClock();
        }

        private void LoadNotes()
        {
            try
            {
                if (File.Exists(dataFile))
                {
                    string json = File.ReadAllText(dataFile);
                    notes = JsonSerializer.Deserialize<List<Note>>(json) ?? new List<Note>();
                    Logger.Log($"Загружено {notes.Count} заметок");
                }
                RefreshGrid();
            }
            catch (Exception ex) { Logger.Log($"Ошибка: {ex.Message}"); }
        }

        private void SaveNotes()
        {
            try
            {
                string json = JsonSerializer.Serialize(notes, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(dataFile, json);
            }
            catch (Exception ex) { Logger.Log($"Ошибка сохранения: {ex.Message}"); }
        }

        private void RefreshGrid()
        {
            var filtered = notes.AsEnumerable();

            if (cmbPriorityFilter.SelectedIndex > 0)
                filtered = filtered.Where(n => n.Priority == "Высокий");

            if (chkShowUnfinished.Checked)
                filtered = filtered.Where(n => n.IsCompleted);

            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                filtered = filtered.Where(n => n.Title == txtSearch.Text);

            dgvNotes.DataSource = null;
            dgvNotes.DataSource = filtered.Select(n => new
            {
                n.Id,
                Название = n.Title,
                Напоминалка = n.ReminderDate.ToString(),
                Приоритет = n.Priority,
                Статус = n.IsCompleted ? "Да" : "Нет"
            }).ToList();

            dgvNotes.Columns["Id"].Visible = false;
            dgvNotes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            lblCount.Text = $"Заметок: {notes.Count}";
        }

        private void DgvNotes_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvNotes.Rows[e.RowIndex].DataBoundItem != null)
            {
                dynamic item = dgvNotes.Rows[e.RowIndex].DataBoundItem;
                string priority = item.Priority;
                if (priority == "Высокий")
                    dgvNotes.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightCoral;
                else if (priority == "Средний")
                    dgvNotes.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightYellow;

            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (Form2 form = new Form2())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    Note newNote = form.GetNote();
                    newNote.Id = notes.Count > 0 ? notes.Max(n => n.Id) + 1 : 1;
                    notes.Add(newNote);
                    SaveNotes();
                    RefreshGrid();
                    Logger.Log($"Добавлено: {newNote.Title}");
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvNotes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заметку!");
                return;
            }
            dynamic selected = dgvNotes.SelectedRows[0].DataBoundItem;
            Note note = notes.First(n => n.Id == selected.Id);
            using (Form2 form = new Form2(note))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    Note updated = form.GetNote();
                    note.Title = updated.Title;
                    note.ReminderDate = updated.ReminderDate;
                    note.Priority = updated.Priority;
                    note.IsCompleted = updated.IsCompleted;
                    note.Content = updated.Content;
                    SaveNotes();
                    RefreshGrid();
                    Logger.Log($"Отредактировано: {note.Title}");
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvNotes.SelectedRows.Count == 0) return;
            if (MessageBox.Show("Удалить?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                dynamic selected = dgvNotes.SelectedRows[0].DataBoundItem;
                Note note = notes.First(n => n.Id == selected.Id);
                notes.Remove(note);
                RefreshGrid();
                Logger.Log($"Удалено: {note.Title}");
            }
        }

        private void StartReminderTimer()
        {
            reminderTimer = new Timer();
            reminderTimer.Interval = 60000;
            reminderTimer.Tick += (s, e) =>
            {
                var now = DateTime.Now;
                var due = notes.Where(n => n.ReminderDate <= now);
                foreach (var note in due)
                {
                    MessageBox.Show($"Напоминание: {note.Title}", "Напоминание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Logger.Log($"Напоминание: {note.Title}");
                }
            };
            reminderTimer.Start();
        }

        private void StartClock()
        {
            Timer clock = new Timer();
            clock.Interval = 1000;
            clock.Tick += (s, e) => lblTime.Text = $"Время: {DateTime.Now:HH:mm:ss}";
            clock.Start();
        }
    }
}  
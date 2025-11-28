using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MultiNotesApp.Configuration;
using MultiNotesApp.Data;
using MultiNotesApp.Enums;
using MultiNotesApp.Models;
using MultiNotesApp.Repositories;
using MultiNotesApp.Services;

namespace MultiNotesApp.Forms
{
    public partial class MainForm : Form
    {
        private readonly User _currentUser;
        private readonly INoteService _noteService;
        private readonly IUserRepository _userRepository;
        private readonly ListView _noteListView;
        private TextBox txtTitle;
        private TextBox txtContent;
        private ComboBox comboAssignedTo;
        private ComboBox comboStatus;
        private Note _selectedNote;

        public MainForm(User user)
        {
            _currentUser = user;
            var connectionString = ConfigurationHelper.GetConnectionString("DefaultConnection");
            var context = new AppDbContext(connectionString);
            var noteRepository = new NoteRepository(context);
            _userRepository = new UserRepository(context);
            _noteService = new NoteService(noteRepository, _userRepository);
            _noteListView = new ListView();
            InitializeComponent();
            LoadFormData(); 
        }

        private async void LoadFormData()
        {
            await Task.WhenAll(LoadUsers(), LoadNotes()); 
        }

        private void InitializeComponent()
        {
            this.Size = new System.Drawing.Size(800, 500);
            this.Text = $"Заметки - Пользователь: {_currentUser.Login}";

            var lblTitle = new Label { Text = "Заголовок:", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            txtTitle = new TextBox { Location = new System.Drawing.Point(100, 20), Width = 200 };
            var lblContent = new Label { Text = "Содержимое:", Location = new System.Drawing.Point(20, 60), AutoSize = true };
            txtContent = new TextBox { Location = new System.Drawing.Point(100, 60), Width = 200, Height = 80, Multiline = true };
            var lblAssignedTo = new Label { Text = "Назначить:", Location = new System.Drawing.Point(20, 150), AutoSize = true };
            comboAssignedTo = new ComboBox { Location = new System.Drawing.Point(100, 150), Width = 100 }; 
            var lblStatus = new Label { Text = "Статус:", Location = new System.Drawing.Point(20, 180), AutoSize = true };
            comboStatus = new ComboBox { Location = new System.Drawing.Point(100, 180), Width = 100 };
            comboStatus.Items.AddRange(new[] { "InProgress", "Completed", "Failed", "Rejected" });
            comboStatus.SelectedIndex = 0;

            var btnCreate = new Button { Text = "Создать", Location = new System.Drawing.Point(320, 20), Width = 80 };
            var btnUpdate = new Button { Text = "Обновить", Location = new System.Drawing.Point(320, 60), Width = 80 };
            var btnDelete = new Button { Text = "Удалить", Location = new System.Drawing.Point(320, 100), Width = 80 };
            var btnHistory = new Button { Text = "История", Location = new System.Drawing.Point(320, 140), Width = 80 };
            var btnLogout = new Button { Text = "Выход", Location = new System.Drawing.Point(660, 20), Width = 80 };

            btnCreate.Click += btnCreate_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnHistory.Click += btnHistory_Click;
            btnLogout.Click += btnLogout_Click;

            _noteListView.Location = new System.Drawing.Point(20, 220);
            _noteListView.Size = new System.Drawing.Size(740, 220);
            _noteListView.View = View.Details;
            _noteListView.Columns.Add("ID", 50);
            _noteListView.Columns.Add("Заголовок", 150);
            _noteListView.Columns.Add("Содержимое", 200);
            _noteListView.Columns.Add("Статус", 100);
            _noteListView.Columns.Add("Создал", 100);
            _noteListView.Columns.Add("Назначен", 100);
            _noteListView.SelectedIndexChanged += NoteListView_SelectedIndexChanged;

            this.Controls.AddRange(new Control[] { lblTitle, txtTitle, lblContent, txtContent, lblAssignedTo, comboAssignedTo, lblStatus, comboStatus, btnCreate, btnUpdate, btnDelete, btnHistory, btnLogout, _noteListView });
        }

        private async void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                string title = txtTitle.Text;
                string content = txtContent.Text;

                if (comboAssignedTo.SelectedItem == null)
                {
                    MessageBox.Show("Выберите пользователя для назначения заметки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (comboStatus.SelectedItem == null)
                {
                    MessageBox.Show("Выберите статус заметки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var selectedUser = (KeyValuePair<int, string>)comboAssignedTo.SelectedItem;
                int assignedToId = selectedUser.Key;

                Console.WriteLine($"AssignedToId из SelectedItem: {assignedToId}"); 

                await _noteService.CreateAsync(title, content, _currentUser.Id, assignedToId);
                MessageBox.Show("Заметка успешно создана", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadNotes();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadUsers()
        {
            try
            {
                var users = await _userRepository.GetAllAsync();
                if (users.Count == 0)
                {
                    MessageBox.Show("В системе нет зарегистрированных пользователей.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                comboAssignedTo.Items.Clear();
                comboAssignedTo.DisplayMember = "Value"; 
                comboAssignedTo.ValueMember = "Key";

                foreach (var user in users)
                {
                    var item = new KeyValuePair<int, string>(user.Id, $"{user.Id}: {user.Login}");
                    comboAssignedTo.Items.Add(item);
                    Console.WriteLine($"Добавлен пользователь: Key={item.Key}, Value={item.Value}"); 
                }

                if (users.Count > 0)
                {
                    comboAssignedTo.SelectedIndex = 0; 
                    Console.WriteLine($"После выбора: SelectedIndex={comboAssignedTo.SelectedIndex}, SelectedValue={comboAssignedTo.SelectedValue}, SelectedItem={comboAssignedTo.SelectedItem}"); // Отладка
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedNote == null)
            {
                MessageBox.Show("Выберите заметку для редактирования", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string title = txtTitle.Text;
                string content = txtContent.Text;
                string status = comboStatus.SelectedItem?.ToString() ?? _selectedNote.Status.ToString();

                if (comboAssignedTo.SelectedItem == null)
                {
                    MessageBox.Show("Выберите пользователя для назначения заметки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var selectedUser = (KeyValuePair<int, string>)comboAssignedTo.SelectedItem;
                int assignedToId = selectedUser.Key;

                await _noteService.UpdateAsync(_selectedNote.Id, title, content, status, assignedToId, _currentUser.Id);
                MessageBox.Show("Заметка успешно обновлена", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadNotes();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedNote == null)
            {
                MessageBox.Show("Выберите заметку для удаления", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                await _noteService.SoftDeleteAsync(_selectedNote.Id, _currentUser.Id);
                MessageBox.Show("Заметка успешно удалена", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadNotes();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnHistory_Click(object sender, EventArgs e)
        {
            if (_selectedNote == null)
            {
                MessageBox.Show("Выберите заметку для просмотра истории", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var history = await _noteService.GetHistoryAsync(_selectedNote.Id, _currentUser.Id);
                var historyMessage = string.Join(Environment.NewLine, history.Select(h => $"[{h.Timestamp}] {h.Action}: OldData={h.OldData}, NewData={h.NewData}"));
                MessageBox.Show(historyMessage, "История изменений", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadNotes()
        {
            Console.WriteLine($"Загрузка заметок в {DateTime.Now:HH:mm:ss}...");
            Console.WriteLine($"Текущее количество элементов в _noteListView: {_noteListView.Items.Count}");
            _noteListView.Items.Clear();
            Console.WriteLine($"После очистки: {_noteListView.Items.Count}");

            var createdNotes = await _noteService.GetByUserAsync(_currentUser.Id, true);
            var assignedNotes = await _noteService.GetByUserAsync(_currentUser.Id, false);
            Console.WriteLine($"Найдено заметок (создано): {createdNotes.Count}, (назначено): {assignedNotes.Count}");

            var uniqueNotes = createdNotes.Concat(assignedNotes)
                .GroupBy(n => n.Id)
                .Select(g => g.First())
                .Where(n => n.Status != NoteStatus.Deleted)
                .ToList();
            Console.WriteLine($"Общее количество уникальных заметок: {uniqueNotes.Count}");

            foreach (var note in uniqueNotes)
            {
                var createdBy = await _userRepository.GetByIdAsync(note.CreatedById);
                var assignedTo = await _userRepository.GetByIdAsync(note.AssignedToId);
                var item = new ListViewItem(new[]
                {
            note.Id.ToString(),
            note.Title,
            note.Content,
            note.Status.ToString(),
            createdBy?.Login ?? "Unknown",
            assignedTo != null ? $"{assignedTo.Id}: {assignedTo.Login}" : "Unknown"
        });
                Console.WriteLine($"Добавление заметки {note.Id} (Создал: {createdBy?.Login}, Назначен: {assignedTo?.Login})");
                _noteListView.Items.Add(item);
            }
            Console.WriteLine($"Итоговое количество элементов в _noteListView: {_noteListView.Items.Count}");
        }

        private void NoteListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_noteListView.SelectedItems.Count > 0)
            {
                var selectedItem = _noteListView.SelectedItems[0];
                _selectedNote = new Note
                {
                    Id = int.Parse(selectedItem.SubItems[0].Text),
                    Title = selectedItem.SubItems[1].Text,
                    Content = selectedItem.SubItems[2].Text,
                    Status = Enum.Parse<NoteStatus>(selectedItem.SubItems[3].Text),
                    AssignedToId = int.Parse(selectedItem.SubItems[5].Text.Split(':')[0].Trim()) 
                };
                txtTitle.Text = _selectedNote.Title;
                txtContent.Text = _selectedNote.Content;
                comboStatus.SelectedItem = _selectedNote.Status.ToString();
                comboAssignedTo.SelectedValue = _selectedNote.AssignedToId; 
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
            var loginForm = new LoginForm();
            loginForm.Show();
        }
    }
}

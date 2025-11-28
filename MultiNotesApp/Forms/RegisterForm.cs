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
using MultiNotesApp.Repositories;
using MultiNotesApp.Services;

namespace MultiNotesApp.Forms
{
    public partial class RegisterForm : Form
    {
        private readonly IAuthService _authService;
        private TextBox txtLogin;
        private TextBox txtPassword;

        public RegisterForm()
        {
            InitializeComponent();
            var connectionString = ConfigurationHelper.GetConnectionString("DefaultConnection");
            var context = new AppDbContext(connectionString);
            var userRepository = new UserRepository(context);
            _authService = new AuthService(userRepository);
        }

        private void InitializeComponent()
        {
            this.Size = new System.Drawing.Size(300, 200);
            this.Text = "Регистрация";

            var lblLogin = new Label { Text = "Логин:", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            txtLogin = new TextBox { Location = new System.Drawing.Point(100, 20), Width = 150 };
            var lblPassword = new Label { Text = "Пароль:", Location = new System.Drawing.Point(20, 60), AutoSize = true };
            txtPassword = new TextBox { Location = new System.Drawing.Point(100, 60), Width = 150, UseSystemPasswordChar = true };
            var btnRegister = new Button { Text = "Зарегистрироваться", Location = new System.Drawing.Point(100, 100), Width = 140 };
            var btnBack = new Button { Text = "Назад", Location = new System.Drawing.Point(100, 130), Width = 80 };

            btnRegister.Click += btnRegister_Click;
            btnBack.Click += btnBack_Click;

            this.Controls.AddRange(new Control[] { lblLogin, txtLogin, lblPassword, txtPassword, btnRegister, btnBack });
        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Text;

            var (success, errorMessage) = await _authService.RegisterAsync(login, password);
            if (!success)
            {
                MessageBox.Show(errorMessage ?? "Некорректный ввод данных", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Регистрация успешна", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            var loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            var loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }
    }
}

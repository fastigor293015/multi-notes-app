using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using MultiNotesApp.Configuration;
using MultiNotesApp.Data;
using MultiNotesApp.Repositories;
using MultiNotesApp.Services;

namespace MultiNotesApp.Forms
{
    public partial class LoginForm : Form
    {
        private readonly IAuthService _authService;

        public LoginForm()
        {
            var connectionString = ConfigurationHelper.GetConnectionString("DefaultConnection");
            var context = new AppDbContext(connectionString);
            context.Database.Migrate();
            var userRepository = new UserRepository(context);
            _authService = new AuthService(userRepository);
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Size = new System.Drawing.Size(300, 200);
            this.Text = "Вход";

            var lblLogin = new Label { Text = "Логин:", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            var txtLogin = new TextBox { Location = new System.Drawing.Point(100, 20), Width = 150 };
            var lblPassword = new Label { Text = "Пароль:", Location = new System.Drawing.Point(20, 60), AutoSize = true };
            var txtPassword = new TextBox { Location = new System.Drawing.Point(100, 60), Width = 150, UseSystemPasswordChar = true };
            var btnLogin = new Button { Text = "Войти", Location = new System.Drawing.Point(100, 100), Width = 90 };
            var btnRegister = new Button { Text = "Регистрация", Location = new System.Drawing.Point(100, 130), Width = 90 };
            var toolTip = new ToolTip();
            toolTip.SetToolTip(txtLogin, "Введите логин (5-20 символов, только буквы и цифры)");
            toolTip.SetToolTip(txtPassword, "Введите пароль (12-20 символов, включая заглавные, строчные, цифры и спецсимволы)");

            btnLogin.Click += btnLogin_Click;
            btnRegister.Click += btnRegister_Click;

            this.Controls.AddRange(new Control[] { lblLogin, txtLogin, lblPassword, txtPassword, btnLogin, btnRegister });

            this.txtLogin = txtLogin;
            this.txtPassword = txtPassword;
        }

        private TextBox txtLogin;
        private TextBox txtPassword;

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Text;

            var (user, errorMessage) = await _authService.LoginAsync(login, password);
            if (user == null)
            {
                MessageBox.Show(errorMessage ?? "Неизвестная ошибка", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var mainForm = new MainForm(user);
            mainForm.Show();
            this.Hide();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            var registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide();
        }
    }
}

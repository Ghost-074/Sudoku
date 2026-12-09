using Sudoku.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Sudoku
{
    public partial class LoginForm : Form
    {
        public int CurrentUserId { get; private set; } = 0;
        public string CurrentUserLogin { get; private set; } = "Гость";

        public LoginForm()
        {
            InitializeComponent();

            ShowPanel(pnlLogin);
        }

        private void ShowPanel(Panel panelToShow)
        {
            pnlLogin.Visible = false;
            pnlRegister.Visible = false;

            // Показываем нужную
            panelToShow.Visible = true;
            panelToShow.BringToFront();
        }
        private void lblGoToRegister_Click(object sender, EventArgs e)
        {
            ShowPanel(pnlRegister);
        }

        // Нажатие на "Войти"
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string phone = txtLoginPhone.Text.Trim();
            string pass = txtLoginPass.Text;

            if (string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Заполните телефон и пароль!"); return;
            }

            // Используем контекст базы данных, созданный через Scaffold
            using (var db = new SudokuContext())
            {
                try
                {
                    // Ищем пользователя по телефону и паролю
                    var user = db.Users.FirstOrDefault(u => u.Phone == phone && u.PasswordHash == pass);

                    if (user != null)
                    {
                        CurrentUserId = user.Id;
                        CurrentUserLogin = user.Login ?? "Игрок";
                        this.DialogResult = DialogResult.OK; // Успешный вход
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Неверный номер телефона или пароль", "Ошибка");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка базы данных: {ex.Message}");
                }
            }
        }

        // ==========================================
        // 2. ПАНЕЛЬ РЕГИСТРАЦИИ (pnlRegister)
        // ==========================================

        // Нажатие на "Уже есть аккаунт? Войти"
        private void lblBackToLogin_Click(object sender, EventArgs e)
        {
            ShowPanel(pnlLogin);
        }

        // Нажатие на кнопку "Зарегистрироваться"
        private void btnRegister_Click(object sender, EventArgs e)
        {
            string login = txtRegLogin.Text.Trim();
            string phone = txtRegPhone.Text.Trim();
            string pass = txtRegPass.Text;
            string confirm = txtRegPassConfirm.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Заполните все поля!"); return;
            }
            if (pass != confirm)
            {
                MessageBox.Show("Пароли не совпадают!"); return;
            }
            if (!chkAgree.Checked)
            {
                MessageBox.Show("Необходимо согласиться с политикой конфиденциальности!"); return;
            }

            using (var db = new SudokuContext())
            {
                try
                {
                    // Проверяем, нет ли уже такого логина или телефона
                    if (db.Users.Any(u => u.Login == login || u.Phone == phone))
                    {
                        MessageBox.Show("Пользователь с таким логином или телефоном уже существует!"); return;
                    }

                    // Создаем нового пользователя
                    var newUser = new User
                    {
                        Login = login,
                        Phone = phone,
                        PasswordHash = pass
                    };

                    db.Users.Add(newUser);
                    db.SaveChanges();

                    MessageBox.Show("Регистрация прошла успешно! Теперь войдите в аккаунт.");

                    txtLoginPhone.Text = phone; // Подставляем телефон на экран входа
                    ShowPanel(pnlLogin);        // Возвращаемся на экран входа
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при регистрации: {ex.Message}");
                }
            }
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            CurrentUserId = 0;
            CurrentUserLogin = "Гость";

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
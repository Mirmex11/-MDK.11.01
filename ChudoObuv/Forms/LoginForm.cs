using System;
using System.Windows.Forms;
using ChudoObuv.Data;
using ChudoObuv.Models;
using ChudoObuv.Services;

namespace ChudoObuv.Forms
{
    public partial class LoginForm : BaseForm
    {
        private readonly UserRepository userRepository = new UserRepository();

        public LoginForm()
        {
            InitializeComponent();
            logoPictureBox.Image = AppResources.Logo;
        }

        private static bool IsAllowedLoginCharacter(char character)
        {
            bool isLatinLetter = (character >= 'a' && character <= 'z') || (character >= 'A' && character <= 'Z');
            return isLatinLetter || char.IsDigit(character) || character == '_' || character == '.' || character == '-';
        }

        private void OnLoginTextBoxKeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) || IsAllowedLoginCharacter(e.KeyChar))
            {
                loginErrorProvider.SetError(loginTextBox, string.Empty);
                return;
            }

            e.Handled = true;
            loginErrorProvider.SetError(
                loginTextBox,
                "Логин состоит из латинских букв, цифр и знаков «_», «.», «-». Проверьте раскладку клавиатуры.");
        }

        private void OnLoginButtonClick(object sender, EventArgs e)
        {
            string login = loginTextBox.Text.Trim();

            if (login.Length == 0)
            {
                loginErrorProvider.SetError(loginTextBox, "Введите логин.");
                UserMessage.ShowWarning("Логин не указан.\n\nВведите логин или нажмите «Войти как гость», чтобы посмотреть каталог.");
                loginTextBox.Focus();
                return;
            }

            User user = null;

            if (!TryExecute(() => user = userRepository.FindByLogin(login)))
            {
                return;
            }

            if (user == null)
            {
                loginErrorProvider.SetError(loginTextBox, "Пользователь не найден.");
                UserMessage.ShowError(
                    "Пользователь с логином «" + login + "» не найден.\n\n" +
                    "Проверьте раскладку клавиатуры и написание логина. Пароль для входа не нужен.");
                loginTextBox.Focus();
                loginTextBox.SelectAll();
                return;
            }

            OpenCatalog(user);
        }

        private void OnGuestButtonClick(object sender, EventArgs e)
        {
            OpenCatalog(null);
        }

        private void OnExitButtonClick(object sender, EventArgs e)
        {
            Close();
        }

        private void OpenCatalog(User user)
        {
            loginErrorProvider.SetError(loginTextBox, string.Empty);
            loginTextBox.Clear();
            Hide();

            try
            {
                using (CatalogForm catalogForm = new CatalogForm(user, false))
                {
                    catalogForm.ShowDialog();
                }
            }
            finally
            {
                Show();
                loginTextBox.Focus();
            }
        }
    }
}

using System.ComponentModel;
using System.Windows.Forms;
using ChudoObuv.Models;
using ChudoObuv.Services;

namespace ChudoObuv.Controls
{
    // Общая шапка окон: логотип, назначение окна и ФИО пользователя в правом верхнем углу.
    public partial class HeaderControl : UserControl
    {
        public HeaderControl()
        {
            InitializeComponent();
            logoPictureBox.Image = AppResources.Logo;
        }

        [Category("Appearance")]
        [DefaultValue("")]
        public string Title
        {
            get { return titleLabel.Text; }
            set { titleLabel.Text = value; }
        }

        public void ShowUser(User user)
        {
            userLabel.Text = user == null ? "Гость" : user.FullName;
            roleLabel.Text = user == null ? "Вход не выполнен" : GetRoleName(user.Role);
        }

        private static string GetRoleName(UserRole role)
        {
            switch (role)
            {
                case UserRole.Administrator:
                    return "Администратор";
                case UserRole.Manager:
                    return "Менеджер";
                default:
                    return "Авторизованный пользователь";
            }
        }
    }
}

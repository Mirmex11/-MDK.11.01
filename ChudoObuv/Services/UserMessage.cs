using System.Windows.Forms;

namespace ChudoObuv.Services
{
    public static class UserMessage
    {
        private const string CompanyName = "Чудо Обувь";

        public static void ShowError(string text)
        {
            MessageBox.Show(text, CompanyName + " — Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ShowWarning(string text)
        {
            MessageBox.Show(text, CompanyName + " — Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ShowInformation(string text)
        {
            MessageBox.Show(text, CompanyName + " — Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // По умолчанию выбрана кнопка «Нет», чтобы случайное нажатие Enter не подтвердило необратимое действие.
        public static bool Confirm(string text)
        {
            DialogResult result = MessageBox.Show(
                text,
                CompanyName + " — Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            return result == DialogResult.Yes;
        }
    }
}

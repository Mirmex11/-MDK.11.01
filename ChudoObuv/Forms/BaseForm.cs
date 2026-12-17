using System;
using System.Windows.Forms;
using ChudoObuv.Data;
using ChudoObuv.Services;

namespace ChudoObuv.Forms
{
    // Общий вид и поведение всех окон: иконка, переходы между окнами, вывод ошибок.
    public partial class BaseForm : Form
    {
        public BaseForm()
        {
            InitializeComponent();
            Icon = AppResources.AppIcon;
        }

        // Следующее окно открывается на месте текущего, чтобы переход выглядел как смена страницы.
        protected DialogResult OpenPage(BaseForm page)
        {
            using (page)
            {
                page.StartPosition = FormStartPosition.Manual;
                page.Bounds = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
                page.WindowState = WindowState;
                page.ShowInTaskbar = false;
                DialogResult result = page.ShowDialog(this);

                if (page.WindowState == FormWindowState.Normal && WindowState == FormWindowState.Normal)
                {
                    Bounds = page.Bounds;
                }

                return result;
            }
        }

        // Возвращает false, если действие прервано ошибкой, о которой уже сообщено пользователю.
        protected bool TryExecute(Action action)
        {
            try
            {
                UseWaitCursor = true;
                action();
                return true;
            }
            catch (OrderProcessingException exception)
            {
                UserMessage.ShowWarning(exception.Message);
            }
            catch (DataAccessException exception)
            {
                UserMessage.ShowError(exception.Message);
            }
            finally
            {
                UseWaitCursor = false;
            }

            return false;
        }
    }
}

using System;
using System.Threading;
using System.Windows.Forms;
using ChudoObuv.Forms;
using ChudoObuv.Services;

namespace ChudoObuv
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += OnThreadException;
            Application.Run(new LoginForm());
        }

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            UserMessage.ShowError(
                "Произошла непредвиденная ошибка: " + e.Exception.Message + Environment.NewLine + Environment.NewLine +
                "Повторите действие. Если ошибка возникнет снова, перезапустите приложение.");
        }
    }
}

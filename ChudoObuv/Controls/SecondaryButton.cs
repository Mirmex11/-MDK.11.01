using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ChudoObuv.Services;

namespace ChudoObuv.Controls
{
    // Кнопка вспомогательного действия.
    [DesignerCategory("Code")]
    public class SecondaryButton : Button
    {
        public SecondaryButton()
        {
            BackColor = AppStyle.SecondaryBackground;
            ForeColor = Color.Black;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderColor = AppStyle.Accent;
            Font = new Font(AppStyle.FontName, 12F);
            Cursor = Cursors.Hand;
        }
    }
}

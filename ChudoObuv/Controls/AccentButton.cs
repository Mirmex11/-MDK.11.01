using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ChudoObuv.Services;

namespace ChudoObuv.Controls
{
    // Кнопка целевого действия.
    [DesignerCategory("Code")]
    public class AccentButton : Button
    {
        public AccentButton()
        {
            BackColor = AppStyle.Accent;
            ForeColor = Color.Black;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderColor = AppStyle.Accent;
            Font = new Font(AppStyle.FontName, 12F, FontStyle.Bold);
            Cursor = Cursors.Hand;
        }
    }
}

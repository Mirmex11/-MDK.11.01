using System.Drawing;
using System.Windows.Forms;

namespace ChudoObuv.Services
{
    // Цвета и шрифт из руководства по стилю (приложение 3).
    public static class AppStyle
    {
        public const string FontName = "Calibri";

        public static readonly Color MainBackground = Color.FromArgb(255, 255, 255);

        public static readonly Color SecondaryBackground = Color.FromArgb(210, 246, 231);

        public static readonly Color Accent = Color.FromArgb(112, 178, 175);

        public static readonly Color LowStock = Color.FromArgb(255, 128, 128);

        public static string FormatMoney(decimal value)
        {
            return value.ToString("N2") + " ₽";
        }

        public static void ApplyGridStyle(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.BackgroundColor = MainBackground;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.GridColor = Accent;
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersDefaultCellStyle.BackColor = SecondaryBackground;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = SecondaryBackground;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font(FontName, 11F, FontStyle.Bold);
            grid.DefaultCellStyle.Font = new Font(FontName, 11F);
            grid.DefaultCellStyle.SelectionBackColor = Accent;
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.RowTemplate.Height = 32;
        }
    }
}

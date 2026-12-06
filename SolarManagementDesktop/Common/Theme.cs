using System.Drawing;
using System.Windows.Forms;

namespace SolarManagement
{
    // Centralized Stitch design system palette and WinForms control styling helpers.
    public static class Theme
    {
        public static readonly Color Navy = ColorTranslator.FromHtml("#1B2A4A");
        public static readonly Color NavyHover = ColorTranslator.FromHtml("#213050");
        public static readonly Color Amber = ColorTranslator.FromHtml("#E67E22");
        public static readonly Color AmberDark = ColorTranslator.FromHtml("#DB7619");
        public static readonly Color Slate = ColorTranslator.FromHtml("#475569");
        public static readonly Color Canvas = ColorTranslator.FromHtml("#F4F6F9");
        public static readonly Color White = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color AltRow = ColorTranslator.FromHtml("#F8FAFC");
        public static readonly Color SelectRow = ColorTranslator.FromHtml("#EDF0FF");
        public static readonly Color GridLine = ColorTranslator.FromHtml("#D9E2EC");
        public static readonly Color TextDark = ColorTranslator.FromHtml("#1F2937");
        public static readonly Color TextMuted = ColorTranslator.FromHtml("#64748B");
        public static readonly Color Green = ColorTranslator.FromHtml("#16A34A");
        public static readonly Color WarningAmber = ColorTranslator.FromHtml("#D97706");
        public static readonly Color Red = ColorTranslator.FromHtml("#DC2626");
        public static readonly Color LowStockBg = ColorTranslator.FromHtml("#FFF8F8");

        public static void StyleButton(Button btn, Color bg, Color? fg = null)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = bg;
            btn.ForeColor = fg ?? Color.White;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleNavButton(Button btn, bool active)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = active ? AmberDark : NavyHover;
            btn.BackColor = active ? Amber : Navy;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10f, active ? FontStyle.Bold : FontStyle.Regular);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(16, 0, 8, 0);
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = GridLine;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            grid.DefaultCellStyle.ForeColor = TextDark;
            grid.DefaultCellStyle.BackColor = White;
            grid.DefaultCellStyle.SelectionBackColor = SelectRow;
            grid.DefaultCellStyle.SelectionForeColor = TextDark;
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            grid.AlternatingRowsDefaultCellStyle.BackColor = AltRow;
            grid.RowTemplate.Height = 32;

            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}

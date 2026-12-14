using System.Drawing;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public static class Theme
    {
        public static Color Back = Color.FromArgb(29, 31, 36);
        public static Color Panel = Color.FromArgb(38, 41, 48);
        public static Color Input = Color.FromArgb(49, 53, 62);
        public static Color Accent = Color.FromArgb(65, 125, 220);
        public static Color Fore = Color.FromArgb(235, 237, 240);

        public static void Apply(Form f)
        {
            f.BackColor = Back;
            f.ForeColor = Fore;
            f.Font = new Font("Segoe UI", 9F);
            f.StartPosition = FormStartPosition.CenterScreen;
        }

        public static Button Button(string text)
        {
            Button b = new Button();
            b.Text = text;
            b.BackColor = Accent;
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.Height = 34;
            b.Width = 110;
            return b;
        }

        public static TextBox TextBox()
        {
            TextBox t = new TextBox();
            t.BackColor = Input;
            t.ForeColor = Fore;
            t.BorderStyle = BorderStyle.FixedSingle;
            t.Height = 27;
            return t;
        }

        public static DataGridView Grid()
        {
            DataGridView g = new DataGridView();
            g.Dock = DockStyle.Fill;
            g.BackgroundColor = Panel;
            g.BorderStyle = BorderStyle.None;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(48, 53, 63);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Fore;
            g.DefaultCellStyle.BackColor = Panel;
            g.DefaultCellStyle.ForeColor = Fore;
            g.DefaultCellStyle.SelectionBackColor = Accent;
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.GridColor = Color.FromArgb(65, 69, 77);
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            return g;
        }
    }
}

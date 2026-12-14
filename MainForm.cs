using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public class MainForm : Form
    {
        string role;
        int maNV;
        Panel side, content;

        public MainForm(string user, string userRole, int employeeId)
        {
            role = userRole; maNV = employeeId;
            Theme.Apply(this);
            Text = "QuanLyNhanSu";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1000, 650);

            side = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = Color.FromArgb(22, 24, 29) };
            content = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Back };
            Controls.Add(content); Controls.Add(side);

            Label brand = new Label { Text = "QuanLyNhanSu", Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White, Location = new Point(20, 25), AutoSize = true };
            side.Controls.Add(brand);
            Label account = new Label { Text = user + "  |  " + (role == "QuanLy" ? "Quản lý" : "Nhân viên"),
                Location = new Point(20, 75), AutoSize = true, ForeColor = Color.LightGray };
            side.Controls.Add(account);

            int y = 125;
            AddNav("Tổng quan", y, () => ShowDashboard()); y += 48;
            AddNav("Nhân viên", y, () => OpenForm(new EmployeeForm(role, maNV))); y += 48;
            if (role == "QuanLy")
            {
                AddNav("Phòng ban", y, () => OpenForm(new DepartmentForm())); y += 48;
                AddNav("Chấm công", y, () => OpenForm(new AttendanceForm())); y += 48;
                AddNav("Bảng lương", y, () => OpenForm(new SalaryForm())); y += 48;
            }
            else
            {
                AddNav("Chấm công của tôi", y, () => OpenForm(new AttendanceForm(maNV))); y += 48;
                AddNav("Lương của tôi", y, () => OpenForm(new SalaryForm(maNV))); y += 48;
            }
            AddNav("Đăng xuất", y + 15, () => Close());
            ShowDashboard();
        }

        void AddNav(string text, int y, Action action)
        {
            Button b = new Button { Text = "   " + text, TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(12, y), Size = new Size(196, 40), FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(31, 34, 41), ForeColor = Color.White };
            b.FlatAppearance.BorderSize = 0; b.Click += (s, e) => action(); side.Controls.Add(b);
        }

        void OpenForm(Form f)
        {
            f.StartPosition = FormStartPosition.CenterParent;
            f.ShowDialog(this);
        }

        void ShowDashboard()
        {
            content.Controls.Clear();
            Label title = new Label { Text = "TỔNG QUAN", Font = new Font("Segoe UI", 22, FontStyle.Bold),
                Location = new Point(35, 30), AutoSize = true, ForeColor = Theme.Fore };
            content.Controls.Add(title);
            try
            {
                var dt = Db.Query("SELECT COUNT(*) AS Tong FROM NhanVien WHERE TrangThai=1");
                var cc = Db.Query("SELECT COUNT(*) AS Tong FROM ChamCong WHERE Ngay=CONVERT(date,GETDATE())");
                AddStat("Nhân viên đang làm việc", dt.Rows[0]["Tong"].ToString(), 40, 115);
                AddStat("Lượt chấm công hôm nay", cc.Rows[0]["Tong"].ToString(), 340, 115);
            }
            catch (Exception ex)
            {
                Label err = new Label { Text = "Chưa tải được dữ liệu: " + ex.Message,
                    Location = new Point(40, 115), AutoSize = true, ForeColor = Color.Orange };
                content.Controls.Add(err);
            }
        }

        void AddStat(string title, string value, int x, int y)
        {
            Panel p = new Panel { Location = new Point(x, y), Size = new Size(260, 130), BackColor = Theme.Panel };
            p.Controls.Add(new Label { Text = title, Location = new Point(18, 20), AutoSize = true, ForeColor = Color.LightGray });
            p.Controls.Add(new Label { Text = value, Location = new Point(18, 55), AutoSize = true,
                Font = new Font("Segoe UI", 27, FontStyle.Bold), ForeColor = Color.White });
            content.Controls.Add(p);
        }
    }
}

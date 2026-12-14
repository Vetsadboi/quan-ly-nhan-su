using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public class LoginForm : Form
    {
        TextBox txtUser, txtPass;

        public LoginForm()
        {
            Theme.Apply(this);
            Text = "QuanLyNhanSu - Đăng nhập";
            Size = new Size(430, 330);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Label title = new Label { Text = "QUẢN LÝ NHÂN SỰ", Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Theme.Fore, AutoSize = true, Location = new Point(85, 35) };
            Controls.Add(title);

            AddLabel("Tên đăng nhập", 65, 105);
            txtUser = Theme.TextBox(); txtUser.SetBounds(65, 130, 285, 28); Controls.Add(txtUser);

            AddLabel("Mật khẩu", 65, 170);
            txtPass = Theme.TextBox(); txtPass.PasswordChar = '*';
            txtPass.SetBounds(65, 195, 285, 28); Controls.Add(txtPass);

            Button btn = Theme.Button("ĐĂNG NHẬP");
            btn.SetBounds(65, 245, 285, 36); btn.Click += Login;
            Controls.Add(btn);
            AcceptButton = btn;
        }

        void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label { Text = text, Location = new Point(x, y), AutoSize = true });
        }

        void Login(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = Db.Query(
                    "SELECT MaTaiKhoan, TenDangNhap, VaiTro, MaNhanVien FROM TaiKhoan WHERE TenDangNhap=@u AND MatKhau=@p AND TrangThai=1",
                    Db.P("@u", txtUser.Text.Trim()), Db.P("@p", txtPass.Text));
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.");
                    return;
                }

                DataRow r = dt.Rows[0];
                int maNV = r["MaNhanVien"] == DBNull.Value ? 0 : Convert.ToInt32(r["MaNhanVien"]);
                MainForm main = new MainForm(r["TenDangNhap"].ToString(), r["VaiTro"].ToString(), maNV);
                Hide();
                main.FormClosed += (s, a) => Close();
                main.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không kết nối được cơ sở dữ liệu.\n" + ex.Message,
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public class EmployeeForm : Form
    {
        DataGridView grid;
        TextBox txtName, txtPhone, txtEmail, txtPosition, txtSalary;
        ComboBox cboDept;
        string role;
        int employeeFilter;

        public EmployeeForm(string userRole, int filter = 0)
        {
            role = userRole;
            employeeFilter = filter;
            Theme.Apply(this); Text = "Quản lý nhân viên"; Size = new Size(1050, 650);
            grid = Theme.Grid(); grid.Location = new Point(20, 210); grid.Size = new Size(990, 380);
            Controls.Add(grid);

            AddLabel("Họ tên", 20, 20); txtName = AddText(20, 45, 190);
            AddLabel("Số điện thoại", 230, 20); txtPhone = AddText(230, 45, 150);
            AddLabel("Email", 400, 20); txtEmail = AddText(400, 45, 190);
            AddLabel("Chức vụ", 610, 20); txtPosition = AddText(610, 45, 150);
            AddLabel("Lương cơ bản", 780, 20); txtSalary = AddText(780, 45, 150);

            AddLabel("Phòng ban", 20, 90);
            cboDept = new ComboBox { Location = new Point(20, 115), Width = 190,
                DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Theme.Input, ForeColor = Theme.Fore };
            Controls.Add(cboDept);

            if (role == "QuanLy")
            {
                Button add = Theme.Button("Thêm"); add.Location = new Point(230, 112); add.Click += AddEmployee; Controls.Add(add);
                Button update = Theme.Button("Cập nhật"); update.Location = new Point(350, 112); update.Click += UpdateEmployee; Controls.Add(update);
                Button delete = Theme.Button("Xóa"); delete.Location = new Point(470, 112); delete.Click += DeleteEmployee; Controls.Add(delete);
                grid.CellClick += SelectRow;
            }
            Button refresh = Theme.Button("Làm mới"); refresh.Location = new Point(590, 112); refresh.Click += (s,e) => LoadData(); Controls.Add(refresh);
            LoadDepartments(); LoadData();
        }

        void AddLabel(string s, int x, int y) { Controls.Add(new Label { Text=s, Location=new Point(x,y), AutoSize=true }); }
        TextBox AddText(int x,int y,int w) { TextBox t=Theme.TextBox(); t.SetBounds(x,y,w,27); Controls.Add(t); return t; }

        void LoadDepartments()
        {
            try {
                DataTable d = Db.Query("SELECT MaPhongBan,TenPhongBan FROM PhongBan");
                cboDept.DataSource=d; cboDept.DisplayMember="TenPhongBan"; cboDept.ValueMember="MaPhongBan";
            } catch {}
        }

        void LoadData()
        {
            string sql = "SELECT nv.MaNhanVien,nv.HoTen,nv.SoDienThoai,nv.Email,nv.ChucVu,nv.LuongCoBan,p.TenPhongBan,nv.TrangThai FROM NhanVien nv LEFT JOIN PhongBan p ON nv.MaPhongBan=p.MaPhongBan";
            if (role != "QuanLy") sql += " WHERE nv.MaNhanVien=" + employeeFilter;
            try { grid.DataSource = Db.Query(sql); } catch(Exception ex) { MessageBox.Show(ex.Message); }
        }

        void AddEmployee(object s, EventArgs e)
        {
            if (txtName.Text.Trim()=="") { MessageBox.Show("Nhập họ tên."); return; }
            try {
                Db.Execute("INSERT INTO NhanVien(HoTen,SoDienThoai,Email,ChucVu,LuongCoBan,MaPhongBan) VALUES(@n,@p,@e,@c,@l,@d)",
                    Db.P("@n",txtName.Text),Db.P("@p",txtPhone.Text),Db.P("@e",txtEmail.Text),Db.P("@c",txtPosition.Text),
                    Db.P("@l",decimal.Parse(txtSalary.Text)),Db.P("@d",cboDept.SelectedValue));
                LoadData(); MessageBox.Show("Đã thêm nhân viên.");
            } catch(Exception ex) { MessageBox.Show("Không thể thêm: "+ex.Message); }
        }

        void UpdateEmployee(object s, EventArgs e)
        {
            if (grid.CurrentRow==null) return;
            try {
                int id=Convert.ToInt32(grid.CurrentRow.Cells["MaNhanVien"].Value);
                Db.Execute("UPDATE NhanVien SET HoTen=@n,SoDienThoai=@p,Email=@e,ChucVu=@c,LuongCoBan=@l,MaPhongBan=@d WHERE MaNhanVien=@id",
                    Db.P("@n",txtName.Text),Db.P("@p",txtPhone.Text),Db.P("@e",txtEmail.Text),Db.P("@c",txtPosition.Text),
                    Db.P("@l",decimal.Parse(txtSalary.Text)),Db.P("@d",cboDept.SelectedValue),Db.P("@id",id));
                LoadData(); MessageBox.Show("Đã cập nhật.");
            } catch(Exception ex) { MessageBox.Show(ex.Message); }
        }

        void DeleteEmployee(object s, EventArgs e)
        {
            if (grid.CurrentRow==null) return;
            int id=Convert.ToInt32(grid.CurrentRow.Cells["MaNhanVien"].Value);
            if(MessageBox.Show("Xóa nhân viên này?","Xác nhận",MessageBoxButtons.YesNo)!=DialogResult.Yes) return;
            try { Db.Execute("DELETE FROM NhanVien WHERE MaNhanVien=@id",Db.P("@id",id)); LoadData(); }
            catch(Exception ex) { MessageBox.Show("Không thể xóa nhân viên đã có dữ liệu liên quan. "+ex.Message); }
        }

        void SelectRow(object s, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex<0) return;
            DataGridViewRow r=grid.Rows[e.RowIndex];
            txtName.Text=Convert.ToString(r.Cells["HoTen"].Value);
            txtPhone.Text=Convert.ToString(r.Cells["SoDienThoai"].Value);
            txtEmail.Text=Convert.ToString(r.Cells["Email"].Value);
            txtPosition.Text=Convert.ToString(r.Cells["ChucVu"].Value);
            txtSalary.Text=Convert.ToString(r.Cells["LuongCoBan"].Value);
        }
    }
}

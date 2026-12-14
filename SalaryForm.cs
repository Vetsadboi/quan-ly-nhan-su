using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public class SalaryForm : Form
    {
        DataGridView grid;
        int employeeFilter;

        public SalaryForm(int filter = 0)
        {
            employeeFilter=filter;
            Theme.Apply(this); Text="Bảng lương"; Size=new Size(950,560);
            grid=Theme.Grid(); grid.Location=new Point(20,90); grid.Size=new Size(890,400); Controls.Add(grid);
            Label title=new Label{Text="BẢNG LƯƠNG NHÂN VIÊN",Font=new Font("Segoe UI",18,FontStyle.Bold),
                Location=new Point(20,25),AutoSize=true}; Controls.Add(title);
            Button refresh=Theme.Button("Tải dữ liệu"); refresh.Location=new Point(760,30); refresh.Click+=(s,e)=>LoadData(); Controls.Add(refresh);
            LoadData();
        }

        void LoadData()
        {
            string sql=@"SELECT n.HoTen,b.Thang,b.Nam,b.SoCong,b.LuongCoBan,b.PhuCap,b.KhauTru,b.ThucLanh
                FROM BangLuong b INNER JOIN NhanVien n ON b.MaNhanVien=n.MaNhanVien";
            if(employeeFilter>0)sql+=" WHERE b.MaNhanVien="+employeeFilter;
            sql+=" ORDER BY b.Nam DESC,b.Thang DESC";
            try{grid.DataSource=Db.Query(sql);}catch(Exception ex){MessageBox.Show(ex.Message);}
        }
    }
}

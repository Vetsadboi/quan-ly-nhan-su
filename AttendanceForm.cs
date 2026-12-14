using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public class AttendanceForm : Form
    {
        DataGridView grid;
        ComboBox cboEmployee;
        DateTimePicker date, timeIn, timeOut;
        TextBox txtNote;
        int employeeFilter;

        public AttendanceForm(int filter = 0)
        {
            employeeFilter=filter;
            Theme.Apply(this); Text="Quản lý chấm công"; Size=new Size(1050,620);
            Controls.Add(new Label{Text="Nhân viên",Location=new Point(20,20),AutoSize=true});
            cboEmployee=new ComboBox{Location=new Point(20,45),Width=220,DropDownStyle=ComboBoxStyle.DropDownList,
                BackColor=Theme.Input,ForeColor=Theme.Fore}; Controls.Add(cboEmployee);
            Controls.Add(new Label{Text="Ngày",Location=new Point(260,20),AutoSize=true});
            date=new DateTimePicker{Location=new Point(260,45),Width=140,Format=DateTimePickerFormat.Short}; Controls.Add(date);
            Controls.Add(new Label{Text="Giờ vào",Location=new Point(420,20),AutoSize=true});
            timeIn=new DateTimePicker{Location=new Point(420,45),Width=120,Format=DateTimePickerFormat.Time,ShowUpDown=true}; Controls.Add(timeIn);
            Controls.Add(new Label{Text="Giờ ra",Location=new Point(560,20),AutoSize=true});
            timeOut=new DateTimePicker{Location=new Point(560,45),Width=120,Format=DateTimePickerFormat.Time,ShowUpDown=true}; Controls.Add(timeOut);
            Controls.Add(new Label{Text="Ghi chú",Location=new Point(700,20),AutoSize=true});
            txtNote=Theme.TextBox(); txtNote.SetBounds(700,45,180,27); Controls.Add(txtNote);

            Button save=Theme.Button("Lưu chấm công"); save.Location=new Point(20,95); save.Width=140; save.Click+=Save; Controls.Add(save);
            Button refresh=Theme.Button("Tải dữ liệu"); refresh.Location=new Point(175,95); refresh.Click+=(s,e)=>LoadData(); Controls.Add(refresh);
            grid=Theme.Grid(); grid.Location=new Point(20,150); grid.Size=new Size(990,410); Controls.Add(grid);
            LoadEmployees(); LoadData();
        }

        void LoadEmployees()
        {
            DataTable d=Db.Query("SELECT MaNhanVien,HoTen FROM NhanVien WHERE TrangThai=1");
            if(employeeFilter>0) d=Db.Query("SELECT MaNhanVien,HoTen FROM NhanVien WHERE MaNhanVien=@id",Db.P("@id",employeeFilter));
            cboEmployee.DataSource=d; cboEmployee.DisplayMember="HoTen"; cboEmployee.ValueMember="MaNhanVien";
            if(employeeFilter>0)cboEmployee.Enabled=false;
        }

        void Save(object s,EventArgs e)
        {
            if(cboEmployee.SelectedValue==null)return;
            try
            {
                int id=Convert.ToInt32(cboEmployee.SelectedValue);
                TimeSpan vao=timeIn.Value.TimeOfDay, ra=timeOut.Value.TimeOfDay;
                if(ra<vao){MessageBox.Show("Giờ ra không được trước giờ vào.");return;}
                Db.Execute(@"IF EXISTS(SELECT 1 FROM ChamCong WHERE MaNhanVien=@id AND Ngay=@ngay)
                    UPDATE ChamCong SET GioVao=@vao,GioRa=@ra,GhiChu=@note WHERE MaNhanVien=@id AND Ngay=@ngay
                    ELSE INSERT INTO ChamCong(MaNhanVien,Ngay,GioVao,GioRa,GhiChu) VALUES(@id,@ngay,@vao,@ra,@note)",
                    Db.P("@id",id),Db.P("@ngay",date.Value.Date),Db.P("@vao",vao),Db.P("@ra",ra),Db.P("@note",txtNote.Text));
                LoadData(); MessageBox.Show("Đã lưu chấm công.");
            }
            catch(Exception ex){MessageBox.Show(ex.Message);}
        }

        void LoadData()
        {
            string sql=@"SELECT c.MaChamCong,n.HoTen,c.Ngay,c.GioVao,c.GioRa,c.GhiChu
                FROM ChamCong c INNER JOIN NhanVien n ON c.MaNhanVien=n.MaNhanVien";
            if(employeeFilter>0)sql+=" WHERE c.MaNhanVien="+employeeFilter;
            sql+=" ORDER BY c.Ngay DESC";
            try{grid.DataSource=Db.Query(sql);}catch(Exception ex){MessageBox.Show(ex.Message);}
        }
    }
}

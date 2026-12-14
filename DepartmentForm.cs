using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public class DepartmentForm : Form
    {
        DataGridView grid;
        TextBox txtName, txtDesc;

        public DepartmentForm()
        {
            Theme.Apply(this); Text="Quản lý phòng ban"; Size=new Size(800,520);
            Controls.Add(new Label{Text="Tên phòng ban",Location=new Point(20,20),AutoSize=true});
            txtName=Theme.TextBox(); txtName.SetBounds(20,45,220,28); Controls.Add(txtName);
            Controls.Add(new Label{Text="Mô tả",Location=new Point(260,20),AutoSize=true});
            txtDesc=Theme.TextBox(); txtDesc.SetBounds(260,45,260,28); Controls.Add(txtDesc);
            Button add=Theme.Button("Thêm"); add.Location=new Point(540,42); add.Click+=Add; Controls.Add(add);
            Button del=Theme.Button("Xóa"); del.Location=new Point(660,42); del.Click+=Delete; Controls.Add(del);
            grid=Theme.Grid(); grid.Location=new Point(20,100); grid.Size=new Size(740,360); Controls.Add(grid);
            LoadData();
        }

        void LoadData(){try{grid.DataSource=Db.Query("SELECT * FROM PhongBan");}catch(Exception ex){MessageBox.Show(ex.Message);}}
        void Add(object s,EventArgs e)
        {
            try{Db.Execute("INSERT INTO PhongBan(TenPhongBan,MoTa) VALUES(@n,@m)",Db.P("@n",txtName.Text),Db.P("@m",txtDesc.Text));LoadData();}
            catch(Exception ex){MessageBox.Show(ex.Message);}
        }
        void Delete(object s,EventArgs e)
        {
            if(grid.CurrentRow==null)return;
            try{Db.Execute("DELETE FROM PhongBan WHERE MaPhongBan=@id",Db.P("@id",grid.CurrentRow.Cells["MaPhongBan"].Value));LoadData();}
            catch(Exception ex){MessageBox.Show("Phòng ban đang được sử dụng hoặc không thể xóa. "+ex.Message);}
        }
    }
}

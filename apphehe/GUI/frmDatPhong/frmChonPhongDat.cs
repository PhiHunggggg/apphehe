using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using apphehe.DAL;

namespace apphehe.GUI.frmDatPhong
{
    public partial class frmChonPhongDat : Form
    {
        public frmChonPhongDat()
        {
            InitializeComponent();
            LoadDanhSachPhong();
        }
        private void SetupDataGridView()
        {
            dataGridView2.RowTemplate.Height = 40;
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.ReadOnly = false;                    // vẫn để false để ComboBox sống
            dataGridView2.EditMode = DataGridViewEditMode.EditOnEnter;

            // === TẤT CẢ CÁC CỘT KHÁC ĐỀU READONLY ===
            foreach (DataGridViewColumn col in dataGridView2.Columns)
            {
                if (!(col is DataGridViewComboBoxColumn) && !(col is DataGridViewButtonColumn))
                {
                    col.ReadOnly = true;          // không cho sửa
                    col.DefaultCellStyle.SelectionBackColor = col.DefaultCellStyle.BackColor; // không hiện highlight khi chọn dòng
                }
            }

            // === CHỈ CHO PHÉP EDIT KHI CLICK VÀO CỘT COMBOBOX ===
            dataGridView2.CellBeginEdit += (s, e) =>
            {
                // Nếu không phải cột ComboBox → hủy edit ngay lập tức
                if (!(dataGridView2.Columns[e.ColumnIndex] is DataGridViewComboBoxColumn))
                {
                    e.Cancel = true;
                }
            };

            // === TỰ ĐỘNG MỞ DROPDOWN KHI CLICK VÀO COMBOBOX ===
            dataGridView2.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && e.ColumnIndex < dataGridView2.Columns.Count &&
                dataGridView2.Columns[e.ColumnIndex] is DataGridViewComboBoxColumn)
                {
                    dataGridView2.BeginEdit(true);
                    if (dataGridView2.EditingControl is ComboBox cb)
                    {
                        cb.DroppedDown = true;  // mở dropdown ngay
                    }
                }
            };

            // Bonus: Enter = Tab (rất mượt khi chọn số phòng xong)
            dataGridView2.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    SendKeys.Send("{TAB}");
                }
            };
        }
        private void LoadDanhSachPhong()
        {
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.AllowUserToResizeColumns = false;
            dataGridView2.AllowUserToResizeRows = false;
            string nhanvienID = StaticThing.MaNV; 

            DataTable bangPhong = PhongDAL.Instance.ThongKePhongTrong();
            DataGridViewComboBoxColumn colChonPhong = new DataGridViewComboBoxColumn();
            colChonPhong.Name = "colChonPhong";
            colChonPhong.HeaderText = "Số phòng đặt";
            colChonPhong.Width = 100;
            colChonPhong.FlatStyle = FlatStyle.Flat;
            bangPhong.Columns.Add("SoPhongChon", typeof(int));   // ← CỘT NÀY PHẢI CÓ!!!
            // Quan trọng: phải Add đủ các giá trị từ 0 đến 10 (hoặc hơn)
            for (int i = 0; i <= 10; i++)
            {
                colChonPhong.Items.Add(i);
            }

            // Cột trong DataTable phải là int, mặc định = 0
            colChonPhong.DataPropertyName = "SoPhongChon"; // cột này trong DataTable phải tồn tại và mặc định = 0

            SetupDataGridView();

            dataGridView2.DataSource = bangPhong;
            dataGridView2.Columns["LoaiPhong"].HeaderText = "Loại phòng";
            dataGridView2.Columns["GiaTien"].HeaderText = "Đơn giá";
            dataGridView2.Columns["TongSoPhong"].HeaderText = "Tổng số phòng";
            dataGridView2.Columns["SoPhongTrong"].HeaderText = "Số phòng trống";
            dataGridView2.Columns["SoPhongDangSuDung"].Visible = false;
            dataGridView2.Columns["SoPhongChon"].Visible = false;
            dataGridView2.Columns["SoPhongDonPhong"].Visible = false;
            dataGridView2.Columns["SoPhongDaDat"].Visible = false;
            dataGridView2.Columns["PhanTramPhongTrong"].HeaderText = "Phần trăm còn lại";
            dataGridView2.Columns["DanhSachPhongTrong"].HeaderText = "Danh sách phòng còn lại";
            dataGridView2.Columns["TongSoPhong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView2.Columns["SoPhongTrong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView2.Columns["PhanTramPhongTrong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView2.Columns.Add(colChonPhong);
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void CapNhatTongHop()
        {
            int tongPhong = 0;
            decimal tongTien = 0;

            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.IsNewRow) continue; // bỏ qua dòng trống nếu có

                int soPhongChon = 0;
                int.TryParse(row.Cells["colChonPhong"].Value?.ToString(), out soPhongChon);

                decimal donGia = 0;
                decimal.TryParse(row.Cells["GiaTien"].Value?.ToString(), out donGia);

                tongPhong += soPhongChon;
                tongTien += soPhongChon * donGia;
            }

            // Cập nhật lên Label
            lblTongTienDuKien.Text = $"{tongTien:N0} ₫";   // định dạng có dấu phẩy
            lblTongTien.Text = lblTongTienDuKien.Text;
            // Nếu bạn có số đêm (ví dụ từ DateTimePicker)

        }
        private void dataGridView2_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            var col = dataGridView2.Columns["colChonPhong"];
            if (col == null) return; // chưa tạo cột → bỏ qua

            if (e.ColumnIndex != col.Index || e.RowIndex < 0)
                return;

            CapNhatTongHop();
        }
        private void dataGridView2_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dataGridView2.CurrentCell.ColumnIndex == dataGridView2.Columns["colChonPhong"].Index
        && e.Control is ComboBox cb)
            {
                // Ngắt event cũ để tránh đăng ký nhiều lần
                cb.SelectedIndexChanged -= ComboBox_SelectedIndexChanged;

                // Lấy số phòng còn lại của dòng hiện tại
                int soPhongCon = Convert.ToInt32(dataGridView2.CurrentRow.Cells["SoPhongTrong"].Value);

                // Xóa hết item cũ
                cb.Items.Clear();

                // Đổ lại từ 0 đến số phòng còn lại (tối đa 10 cũng được)
                for (int i = 0; i <= soPhongCon && i <= 10; i++)
                {
                    cb.Items.Add(i);
                }

                // Giữ lại giá trị cũ nếu hợp lệ, không thì về 0
                int giaTriHienTai = 0;
                if (dataGridView2.CurrentCell.Value != null && dataGridView2.CurrentCell.Value != DBNull.Value)
                    giaTriHienTai = Convert.ToInt32(dataGridView2.CurrentCell.Value);

                cb.SelectedItem = (giaTriHienTai <= soPhongCon) ? giaTriHienTai : 0;

                cb.DropDownStyle = ComboBoxStyle.DropDownList;

                // Gắn lại event kiểm tra khi người dùng chọn
                cb.SelectedIndexChanged += ComboBox_SelectedIndexChanged;
            }
        }
        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cb = sender as ComboBox;
            if (cb == null) return;

            int soPhongCon = Convert.ToInt32(dataGridView2.CurrentRow.Cells["SoPhongTrong"].Value);
            int chon = Convert.ToInt32(cb.SelectedItem);

            if (chon > soPhongCon)
            {
                MessageBox.Show($"Chỉ còn {soPhongCon} phòng trống loại này!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cb.SelectedItem = soPhongCon;   // tự động giảm về tối đa
            }
        }

        private void frmChonPhongDat_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'quan_Ly_Khach_SanDataSet.Voucher' table. You can move, or remove it, as needed.
            this.voucherTableAdapter.Fill(this.quan_Ly_Khach_SanDataSet.Voucher);

        }
    }
}

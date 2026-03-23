using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration; // Add this line at the top
using System.Data;
using System.Data.SqlClient; // Add this if missing
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace QuanLyThuVien
{
    public partial class frm_Reader : Form
    {
        private DataTable readersTable; // Add this line

        public frm_Reader()
{
            InitializeComponent();
    
            // Đăng ký sự kiện Click cho các nút với hàm tương ứng
            btn_add.Click += btnThem_Click;   // Gắn với hàm thêm bạn đã viết sẵn
            btn_delete.Click += btnXoa_Click; // Gắn với hàm xóa bạn đã viết sẵn
            btn_edit.Click += btn_edit_Click; // Gắn với hàm sửa mới thêm ở trên
            btn_new.Click += btn_new_Click;   // Gắn với hàm làm mới ở trên
            btn_listbook.Click += btn_listbook_Click;
            btn_Muon.Click += btn_Muon_Click;
        }

        private void frm_Reader_Load(object sender, EventArgs e)
        {
            // Thêm dữ liệu cho ComboBox Giới Tính
            comboBox2.Items.Clear();
            comboBox2.Items.Add("Nam");
            comboBox2.Items.Add("Nữ");
            // Mặc định chọn Nam (hoặc bạn có thể để -1 nếu không muốn chọn sẵn)
            comboBox2.SelectedIndex = 0;

            LoadReaders(); // Chỉ cần gọi 1 lần là đủ
        }

        private void ClearInputs()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            // Reset DateTimePicker to now (safer than setting Text)
            dateTimePicker1.Value = DateTime.Now;
            comboBox2.SelectedIndex = -1; // Bỏ chọn giới tính

            textBox1.Focus(); // Đưa con trỏ chuột về ô Mã Số
        }

        private void LoadReaders()
        {

            var cs = GetConnectionString();
            if (string.IsNullOrEmpty(cs))
            {
                MessageBox.Show("Connection string 'LibraryDb' không tìm thấy. Hãy thêm vào App.config.", "Cấu hình thiếu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var conn = new SqlConnection(cs))
                using (var cmd = new SqlCommand("SELECT Id, ReaderCode, Name, Address, Birth, Email, Gender FROM Readers ORDER BY Id", conn))
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    readersTable = new DataTable();
                    adapter.Fill(readersTable);
                    dgv_listreader.DataSource = readersTable;

                    dgv_listreader.DataSource = readersTable;
                    if (dgv_listreader.Columns.Contains("Id"))
                        dgv_listreader.Columns["Id"].Visible = false;

                    if (dgv_listreader.Columns.Contains("ReaderCode"))
                        dgv_listreader.Columns["ReaderCode"].HeaderText = "ID";

                    if (dgv_listreader.Columns.Contains("Name"))
                        dgv_listreader.Columns["Name"].HeaderText = "Tên";

                    if (dgv_listreader.Columns.Contains("Address"))
                        dgv_listreader.Columns["Address"].HeaderText = "Địa Chỉ";

                    if (dgv_listreader.Columns.Contains("Birth"))
                        dgv_listreader.Columns["Birth"].HeaderText = "Ngày Sinh";

                    if (dgv_listreader.Columns.Contains("Email"))
                        dgv_listreader.Columns["Email"].HeaderText = "Email";

                    if (dgv_listreader.Columns.Contains("Gender"))
                        dgv_listreader.Columns["Gender"].HeaderText = "Giới Tính";
                }

                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu độc giả: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Dgv_listreader_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv_listreader.CurrentRow == null || dgv_listreader.CurrentRow.Index < 0) return;
            try
            {
                DataGridViewRow row = dgv_listreader.CurrentRow;

                textBox1.Text = row.Cells["ReaderCode"].Value?.ToString();
                textBox2.Text = row.Cells["Name"].Value?.ToString();
                textBox3.Text = row.Cells["Address"].Value?.ToString();

                // Safely set DateTimePicker from DB value
                var birthVal = row.Cells["Birth"].Value;
                if (birthVal != null && birthVal != DBNull.Value)
                {
                    DateTime parsed;
                    if (DateTime.TryParse(birthVal.ToString(), out parsed))
                        dateTimePicker1.Value = parsed;
                    else
                        dateTimePicker1.Value = DateTime.Now;
                }
                else
                {
                    dateTimePicker1.Value = DateTime.Now;
                }

                textBox4.Text = row.Cells["Email"].Value?.ToString();
                comboBox2.Text = row.Cells["Gender"].Value?.ToString();
            }
            catch (Exception)
            {
                // Bỏ qua lỗi nếu click vào dòng trống
            }
        }

        private string GetConnectionString()
        {
            // Replace "LibraryDb" with your actual connection string name if different
            return ConfigurationManager.ConnectionStrings["LibraryDb"]?.ConnectionString;
        }

        // Add this method to your frm_Reader class
        /*private void ClearInputs()
        {
            // Clear all input controls, e.g. TextBoxes, ComboBoxes, etc.
            // Example:
            // txtReaderCode.Text = "";
            // txtName.Text = "";
            // txtAddress.Text = "";
            // txtEmail.Text = "";
            // dtpBirth.Value = DateTime.Now;
            // cmbGender.SelectedIndex = -1;

            // Keep existing comments and implement clearing for current controls:
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            comboBox1.Text = "";
            comboBox2.Text = "";

            // Keep existing comments and implement clearing for current controls:
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            comboBox1.Text = "";
            comboBox2.Text = "";

            // Keep existing comments and implement clearing for current controls:
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            comboBox1.Text = "";
            comboBox2.Text = "";

            // Keep existing comments and implement clearing for current controls:
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            comboBox1.Text = "";
            comboBox2.Text = "";
          }*/

        // Add this method to your frm_Reader class
        private void label5_Click(object sender, EventArgs e)
        {
            // You can leave this empty or add logic if needed
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Vui lòng nhập ít nhất Mã Độc Giả và Tên Độc Giả!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    string query = "INSERT INTO Readers (ReaderCode, Name, Address, Birth, Email, Gender) " +
                                   "VALUES (@ReaderCode, @Name, @Address, @Birth, @Email, @Gender)";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ReaderCode", textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@Name", textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@Address", textBox3.Text.Trim());
                        // Use DateTimePicker.Value for Birth (no more comboBox1)
                        cmd.Parameters.AddWithValue("@Birth", dateTimePicker1.Value);
                        cmd.Parameters.AddWithValue("@Email", textBox4.Text.Trim());
                        cmd.Parameters.AddWithValue("@Gender", comboBox2.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Thêm độc giả thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadReaders(); // Tải lại danh sách
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập Mã Độc Giả cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    string query = "UPDATE Readers SET Name = @Name, Address = @Address, Birth = @Birth, Email = @Email, Gender = @Gender WHERE ReaderCode = @ReaderCode";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        // Truyền tham số giống như hàm Thêm của bạn
                        cmd.Parameters.AddWithValue("@ReaderCode", textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@Name", textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@Address", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@Birth", dateTimePicker1.Value);
                        cmd.Parameters.AddWithValue("@Email", textBox4.Text.Trim());
                        cmd.Parameters.AddWithValue("@Gender", comboBox2.Text.Trim());

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Cập nhật thông tin độc giả thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy Mã Độc Giả này để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                LoadReaders(); // Tải lại DataGridView để thấy thay đổi
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Vui lòng chọn độc giả cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dialogResult = MessageBox.Show("Bạn có chắc chắn muốn xóa độc giả này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    using (var conn = new SqlConnection(GetConnectionString()))
                    {
                        conn.Open();
                        string query = "DELETE FROM Readers WHERE ReaderCode = @ReaderCode";
                        using (var cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@ReaderCode", textBox1.Text.Trim());
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            else
                                MessageBox.Show("Không tìm thấy Mã Độc Giả này để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    LoadReaders();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btn_new_Click(object sender, EventArgs e)
        {
            ClearInputs();
            dgv_listreader.ClearSelection(); // Tùy chọn: Bỏ highlight các dòng đang chọn trên DataGridView
        }

        private void btn_listbook_Click(object sender, EventArgs e)
        {
            // Khởi tạo form Danh Mục Sách
            frm_listbook listBookForm = new frm_listbook();

            // Ẩn form Độc Giả hiện tại
            this.Hide();

            // Hiển thị form Danh Mục Sách
            listBookForm.Show();

            // Xử lý sự kiện: Khi đóng form Danh Mục Sách, sẽ hiển thị lại form Độc Giả 
            // (hoặc bạn có thể dùng this.Close() nếu muốn đóng hẳn app)
            listBookForm.FormClosed += (s, args) => this.Show();
        }
        private void btn_Muon_Click(object sender, EventArgs e)
        {
            // Khởi tạo form Danh Mục Sách
            frm_Muon MuonForm = new frm_Muon();

            // Ẩn form Độc Giả hiện tại
            this.Hide();

            // Hiển thị form Danh Mục Sách
            MuonForm.Show();

            // Xử lý sự kiện: Khi đóng form Danh Mục Sách, sẽ hiển thị lại form Độc Giả 
            // (hoặc bạn có thể dùng this.Close() nếu muốn đóng hẳn app)
            MuonForm.FormClosed += (s, args) => this.Show();
        }

        private void btn_add_Click(object sender, EventArgs e)
        {

        }

        private void grp_info_Enter(object sender, EventArgs e)
        {

        }

        private void btn_new_Click_1(object sender, EventArgs e)
        {

        }

        private void btn_delete_Click(object sender, EventArgs e)
        {

        }

        private void btn_edit_Click_1(object sender, EventArgs e)
        {

        }
    }
}

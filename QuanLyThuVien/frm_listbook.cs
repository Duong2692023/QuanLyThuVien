using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class frm_listbook : Form
    {
        private DataTable booksTable;

        public frm_listbook()
        {
            InitializeComponent();

            // Đăng ký các sự kiện khi form khởi tạo
            this.Load += Frm_listbook_Load;

            // Đăng ký sự kiện cho các nút
            btn_add.Click += Btn_add_Click;
            btn_edit.Click += Btn_edit_Click;
            btn_delete.Click += Btn_delete_Click;
            btn_new.Click += Btn_new_Click;
            btn_user.Click += Btn_user_Click;
            //btn_Muon.Click += btn_Muon_Click;

            // Đăng ký sự kiện tìm kiếm và click grid
            textBox7.TextChanged += TextBox7_TextChanged;
            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;

        }

        private string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["LibraryDb"]?.ConnectionString;
        }

        private void Frm_listbook_Load(object sender, EventArgs e)
        {
            // Nạp dữ liệu sẵn cho ComboBox Nhà Xuất Bản
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new string[] { "Nhà XB Kim Đồng", "Nhà XB Chính Trị Quốc Gia", "Nhà XB Việt Nam" });

            // Nạp dữ liệu sẵn cho ComboBox Loại Sách
            comboBox2.Items.Clear();
            comboBox2.Items.AddRange(new string[] { "Vật Lý", "Toán", "Văn Học", "Lập trình C#", "Triết học" });

            LoadBooks();
        }

        private void ClearInputs()
        {
            textBox1.Clear(); // Mã số Sách
            textBox2.Clear(); // Tên Sách
            textBox3.Clear(); // Tác giả
            comboBox1.SelectedIndex = -1; // Mã Số Nhà XB
            comboBox2.SelectedIndex = -1; // Mã Loại Sách
            textBox4.Clear(); // Năm XB
            textBox5.Clear(); // Lần XB
            textBox6.Clear(); // Số Lượng
            textBox7.Clear(); // Tìm kiếm

            textBox1.Focus();
        }

        private void LoadBooks(string searchQuery = "")
        {
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    // Lọc theo Mã Sách hoặc Tác Giả nếu có từ khóa
                    string query = "SELECT Id, BookCode, BookName, Author, Publisher, Category, PublishYear, Edition, Quantity FROM Books ";
                    if (!string.IsNullOrWhiteSpace(searchQuery))
                    {
                        query += "WHERE BookCode LIKE @Search OR Author LIKE @Search ";
                    }
                    query += "ORDER BY Id DESC";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(searchQuery))
                        {
                            cmd.Parameters.AddWithValue("@Search", "%" + searchQuery.Trim() + "%");
                        }

                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            booksTable = new DataTable();
                            adapter.Fill(booksTable);
                            dataGridView1.DataSource = booksTable;

                            // Ẩn cột Id và đổi tên hiển thị
                            if (dataGridView1.Columns.Contains("Id")) dataGridView1.Columns["Id"].Visible = false;
                            if (dataGridView1.Columns.Contains("BookCode")) dataGridView1.Columns["BookCode"].HeaderText = "Mã Sách";
                            if (dataGridView1.Columns.Contains("BookName")) dataGridView1.Columns["BookName"].HeaderText = "Tên Sách";
                            if (dataGridView1.Columns.Contains("Author")) dataGridView1.Columns["Author"].HeaderText = "Tác Giả";
                            if (dataGridView1.Columns.Contains("Publisher")) dataGridView1.Columns["Publisher"].HeaderText = "Nhà XB";
                            if (dataGridView1.Columns.Contains("Category")) dataGridView1.Columns["Category"].HeaderText = "Loại Sách";
                            if (dataGridView1.Columns.Contains("PublishYear")) dataGridView1.Columns["PublishYear"].HeaderText = "Năm XB";
                            if (dataGridView1.Columns.Contains("Edition")) dataGridView1.Columns["Edition"].HeaderText = "Lần XB";
                            if (dataGridView1.Columns.Contains("Quantity")) dataGridView1.Columns["Quantity"].HeaderText = "Số Lượng";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0) return;
            try
            {
                DataGridViewRow row = dataGridView1.CurrentRow;
                textBox1.Text = row.Cells["BookCode"].Value?.ToString();
                textBox2.Text = row.Cells["BookName"].Value?.ToString();
                textBox3.Text = row.Cells["Author"].Value?.ToString();
                comboBox1.Text = row.Cells["Publisher"].Value?.ToString();
                comboBox2.Text = row.Cells["Category"].Value?.ToString();
                textBox4.Text = row.Cells["PublishYear"].Value?.ToString();
                textBox5.Text = row.Cells["Edition"].Value?.ToString();
                textBox6.Text = row.Cells["Quantity"].Value?.ToString();
            }
            catch (Exception) { /* Bỏ qua lỗi click dòng trống */ }
        }

        private void TextBox7_TextChanged(object sender, EventArgs e)
        {
            // Tự động tìm kiếm khi gõ phím
            LoadBooks(textBox7.Text);
        }

        private void Btn_new_Click(object sender, EventArgs e)
        {
            ClearInputs();
            LoadBooks(); // Reset lại bảng về ban đầu
            dataGridView1.ClearSelection();
        }

        private void Btn_add_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Vui lòng nhập ít nhất Mã Sách và Tên Sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    string query = "INSERT INTO Books (BookCode, BookName, Author, Publisher, Category, PublishYear, Edition, Quantity) " +
                                   "VALUES (@BookCode, @BookName, @Author, @Publisher, @Category, @PublishYear, @Edition, @Quantity)";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BookCode", textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@BookName", textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@Author", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@Publisher", comboBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@Category", comboBox2.Text.Trim());

                        // Parse kiểu số (nếu rỗng thì lưu 0 hoặc null, ở đây tạm lưu 0)
                        cmd.Parameters.AddWithValue("@PublishYear", int.TryParse(textBox4.Text, out int year) ? year : 0);
                        cmd.Parameters.AddWithValue("@Edition", int.TryParse(textBox5.Text, out int ed) ? ed : 0);
                        cmd.Parameters.AddWithValue("@Quantity", int.TryParse(textBox6.Text, out int qty) ? qty : 0);

                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Thêm sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBooks();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Btn_edit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Vui lòng chọn Mã Sách cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    string query = "UPDATE Books SET BookName = @BookName, Author = @Author, Publisher = @Publisher, " +
                                   "Category = @Category, PublishYear = @PublishYear, Edition = @Edition, Quantity = @Quantity " +
                                   "WHERE BookCode = @BookCode";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BookCode", textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@BookName", textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@Author", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@Publisher", comboBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@Category", comboBox2.Text.Trim());

                        cmd.Parameters.AddWithValue("@PublishYear", int.TryParse(textBox4.Text, out int year) ? year : 0);
                        cmd.Parameters.AddWithValue("@Edition", int.TryParse(textBox5.Text, out int ed) ? ed : 0);
                        cmd.Parameters.AddWithValue("@Quantity", int.TryParse(textBox6.Text, out int qty) ? qty : 0);

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                            MessageBox.Show("Cập nhật sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show("Không tìm thấy Mã Sách này để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Btn_delete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Vui lòng chọn sách cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa cuốn sách này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (var conn = new SqlConnection(GetConnectionString()))
                    {
                        conn.Open();
                        string query = "DELETE FROM Books WHERE BookCode = @BookCode";
                        using (var cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@BookCode", textBox1.Text.Trim());
                            int rows = cmd.ExecuteNonQuery();
                            if (rows > 0)
                            {
                                MessageBox.Show("Xóa sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                ClearInputs();
                            }
                            else
                                MessageBox.Show("Không tìm thấy Mã Sách này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    LoadBooks();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void Btn_user_Click(object sender, EventArgs e)
        {
            // Khởi tạo form Danh Mục Sách
            frm_Reader ReaderForm = new frm_Reader();

            // Ẩn form Độc Giả hiện tại
            this.Hide();

            // Hiển thị form Danh Mục Sách
            ReaderForm.Show();

            // Xử lý sự kiện: Khi đóng form Danh Mục Sách, sẽ hiển thị lại form Độc Giả 
            // (hoặc bạn có thể dùng this.Close() nếu muốn đóng hẳn app)
            ReaderForm.FormClosed += (s, args) => this.Show();
        }
        //private void btn_Muon_Click(object sender, EventArgs e)
        //{
        //    // Khởi tạo form Danh Mục Sách
        //    frm_Muon MuonForm = new frm_Muon();

        //    // Ẩn form Độc Giả hiện tại
        //    this.Hide();

        //    // Hiển thị form Danh Mục Sách
        //    MuonForm.Show();

        //    // Xử lý sự kiện: Khi đóng form Danh Mục Sách, sẽ hiển thị lại form Độc Giả 
        //    // (hoặc bạn có thể dùng this.Close() nếu muốn đóng hẳn app)
        //    MuonForm.FormClosed += (s, args) => this.Show();
        //}

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // You can leave this empty or add logic as needed
        }
    }
}
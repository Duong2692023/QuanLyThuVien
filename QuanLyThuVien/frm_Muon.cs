using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class form_Muon : Form
    {
        private DataTable borrowTable;

        public form_Muon()
        {
            InitializeComponent();

            // Đăng ký các sự kiện
            this.Load += Form_Muon_Load;
            btn_Mn.Click += Btn_Mn_Click;
            btn_edit.Click += Btn_edit_Click;
            btn_delete.Click += Btn_delete_Click;
            btn_new.Click += Btn_new_Click;
            btn_search.Click += Btn_search_Click;
            txtb_search.TextChanged += Txtb_search_TextChanged; // Tìm kiếm theo thời gian thực
            btn_user.Click += Btn_user_Click;



            dgv_Muon.SelectionChanged += Dgv_Muon_SelectionChanged;
            cbo_ID.SelectedIndexChanged += Cbo_ID_SelectedIndexChanged;

            // Khóa ô Tên Độc Giả vì ô này chỉ dùng để hiển thị tự động
            txtb_ID.ReadOnly = true;
        }

        private string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["LibraryDb"]?.ConnectionString;
        }

        private void Form_Muon_Load(object sender, EventArgs e)
        {
            LoadReadersToComboBox();
            LoadBorrowData();
        }

        // Tải danh sách Mã Độc Giả vào ComboBox
        private void LoadReadersToComboBox()
        {
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    string query = "SELECT ReaderCode FROM Readers";
                    using (var cmd = new SqlCommand(query, conn))
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dtReaders = new DataTable();
                        adapter.Fill(dtReaders);

                        cbo_ID.DataSource = dtReaders;
                        cbo_ID.DisplayMember = "ReaderCode";
                        cbo_ID.ValueMember = "ReaderCode";
                        cbo_ID.SelectedIndex = -1; // Để trống lúc đầu
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách Mã Độc Giả: " + ex.Message);
            }
        }

        // Sự kiện: Tự động điền Tên Độc Giả khi chọn Mã Độc Giả
        private void Cbo_ID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbo_ID.SelectedIndex == -1 || cbo_ID.SelectedValue == null)
            {
                txtb_ID.Clear();
                return;
            }

            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    string query = "SELECT Name FROM Readers WHERE ReaderCode = @ReaderCode";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ReaderCode", cbo_ID.SelectedValue.ToString());
                        var result = cmd.ExecuteScalar();
                        txtb_ID.Text = result != null ? result.ToString() : "";
                    }
                }
            }
            catch { /* Bỏ qua lỗi kết nối tạm thời lúc init */ }
        }

        private void LoadBorrowData(string searchQuery = "")
        {
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    // Dùng LEFT JOIN để lấy được Tên Độc Giả từ bảng Readers
                    string query = @"
                        SELECT 
                            b.TicketID, 
                            b.ReaderCode, 
                            r.Name AS ReaderName, 
                            b.BorrowDate 
                        FROM BorrowTickets b
                        LEFT JOIN Readers r ON b.ReaderCode = r.ReaderCode ";

                    if (!string.IsNullOrWhiteSpace(searchQuery))
                    {
                        query += "WHERE b.TicketID LIKE @Search OR b.ReaderCode LIKE @Search ";
                    }
                    query += "ORDER BY b.BorrowDate DESC";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(searchQuery))
                        {
                            cmd.Parameters.AddWithValue("@Search", "%" + searchQuery.Trim() + "%");
                        }

                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            borrowTable = new DataTable();
                            adapter.Fill(borrowTable);
                            dgv_Muon.DataSource = borrowTable;

                            // Đổi tên Header hiển thị cho giống ảnh của bạn
                            if (dgv_Muon.Columns.Contains("TicketID")) dgv_Muon.Columns["TicketID"].HeaderText = "Số Phiếu Mượn";
                            if (dgv_Muon.Columns.Contains("ReaderCode")) dgv_Muon.Columns["ReaderCode"].HeaderText = "Mã Số Độc Giả";
                            if (dgv_Muon.Columns.Contains("ReaderName")) dgv_Muon.Columns["ReaderName"].HeaderText = "Tên Độc Giả";
                            if (dgv_Muon.Columns.Contains("BorrowDate")) dgv_Muon.Columns["BorrowDate"].HeaderText = "Ngày Mượn";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtb_IDMuon.Clear();
            cbo_ID.SelectedIndex = -1;
            txtb_ID.Clear();
            dtp_NgayMuon.Value = DateTime.Now;
            txtb_search.Clear();
            txtb_IDMuon.Focus();
        }

        private void Dgv_Muon_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv_Muon.CurrentRow == null || dgv_Muon.CurrentRow.Index < 0) return;
            try
            {
                DataGridViewRow row = dgv_Muon.CurrentRow;
                txtb_IDMuon.Text = row.Cells["TicketID"].Value?.ToString();
                cbo_ID.Text = row.Cells["ReaderCode"].Value?.ToString();

                // Ngày mượn
                var dateVal = row.Cells["BorrowDate"].Value;
                if (dateVal != null && dateVal != DBNull.Value)
                {
                    dtp_NgayMuon.Value = Convert.ToDateTime(dateVal);
                }
            }
            catch { }
        }

        private void Btn_new_Click(object sender, EventArgs e)
        {
            ClearInputs();
            LoadBorrowData();
        }

        private void Btn_Mn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtb_IDMuon.Text) || cbo_ID.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập Số Phiếu Mượn và chọn Mã Độc Giả!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    string query = "INSERT INTO BorrowTickets (TicketID, ReaderCode, BorrowDate) VALUES (@TicketID, @ReaderCode, @BorrowDate)";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TicketID", txtb_IDMuon.Text.Trim());
                        cmd.Parameters.AddWithValue("@ReaderCode", cbo_ID.Text.Trim());
                        cmd.Parameters.AddWithValue("@BorrowDate", dtp_NgayMuon.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Tạo phiếu mượn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBorrowData();
                ClearInputs();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // Lỗi trùng khóa chính (Trùng Số Phiếu Mượn)
                    MessageBox.Show("Số Phiếu Mượn này đã tồn tại. Vui lòng nhập số khác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Btn_edit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtb_IDMuon.Text))
            {
                MessageBox.Show("Vui lòng chọn phiếu mượn cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    string query = "UPDATE BorrowTickets SET ReaderCode = @ReaderCode, BorrowDate = @BorrowDate WHERE TicketID = @TicketID";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TicketID", txtb_IDMuon.Text.Trim());
                        cmd.Parameters.AddWithValue("@ReaderCode", cbo_ID.Text.Trim());
                        cmd.Parameters.AddWithValue("@BorrowDate", dtp_NgayMuon.Value);

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                            MessageBox.Show("Cập nhật phiếu mượn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show("Không tìm thấy Số Phiếu Mượn này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                LoadBorrowData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Btn_delete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtb_IDMuon.Text))
            {
                MessageBox.Show("Vui lòng chọn phiếu mượn cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa phiếu mượn này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (var conn = new SqlConnection(GetConnectionString()))
                    {
                        conn.Open();
                        string query = "DELETE FROM BorrowTickets WHERE TicketID = @TicketID";
                        using (var cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@TicketID", txtb_IDMuon.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBorrowData();
                    ClearInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Btn_search_Click(object sender, EventArgs e)
        {
            LoadBorrowData(txtb_search.Text);
        }

        private void Txtb_search_TextChanged(object sender, EventArgs e)
        {
            LoadBorrowData(txtb_search.Text);
        }

        // --- Các hàm event rỗng (giữ lại để không bị lỗi Designer) ---
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void txtb_IDMuon_TextChanged(object sender, EventArgs e) { }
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
        /*private void btn_listbook_Click(object sender, EventArgs e)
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
        }*/
    }
}
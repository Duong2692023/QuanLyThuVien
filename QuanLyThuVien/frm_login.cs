using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class frm_login : Form
    {
        private int attempts = 0;

        // Thay bằng auth thật (DB/API) khi cần
        private readonly Dictionary<string, string> users = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "admin", "admin" }
        };

        public frm_login()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            // Mask mật khẩu
            if (txtbox_MatKhau != null) txtbox_MatKhau.UseSystemPasswordChar = true;

            // Ràng buộc kích thước nhập
            if (txtbox_name != null) txtbox_name.MaxLength = 50;
            if (txtbox_MatKhau != null) txtbox_MatKhau.MaxLength = 50;

            // Wire Designer buttons (names from Designer: btn_login, btn_Huy)
            if (btn_login != null)
            {
                btn_login.Click -= Btn_login_Click;
                btn_login.Click += Btn_login_Click;
                this.AcceptButton = btn_login;
            }

            if (btn_Huy != null)
            {
                btn_Huy.Click -= BtnCancel_Click;
                btn_Huy.Click += BtnCancel_Click;
                this.CancelButton = btn_Huy;
            }

            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Btn_login_Click(object sender, EventArgs e)
        {
            PerformLogin();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void PerformLogin()
        {
            var username = txtbox_name?.Text.Trim() ?? string.Empty;
            var password = txtbox_MatKhau?.Text ?? string.Empty;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (users.TryGetValue(username, out var expectedPassword) && expectedPassword == password)
            {
                // Successful login: open frm_Reader
                var readerForm = new frm_Reader();
                this.Hide();
                readerForm.FormClosed += (s, ev) => this.Close();
                readerForm.Show();
                return;
            }

            attempts++;
            if (attempts >= 3)
            {
                MessageBox.Show("Bạn đã thử quá nhiều lần. Ứng dụng sẽ đóng.", "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            MessageBox.Show($"Tên đăng nhập hoặc mật khẩu không đúng. Bạn còn {3 - attempts} lần thử.", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtbox_MatKhau?.SelectAll();
            txtbox_MatKhau?.Focus();
        }

        private void txtbox_name_TextChanged(object sender, EventArgs e)
        {

        }

        private void frm_login_Load(object sender, EventArgs e)
        {

        }
    }
}
